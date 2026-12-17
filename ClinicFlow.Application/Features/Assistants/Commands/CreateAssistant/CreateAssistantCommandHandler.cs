using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.Application.Features.Assistants.Mappers;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Employee;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Assistants.Commands.CreateAssistant;

public class CreateAssistantCommandHandler(
    ILogger<CreateAssistantCommandHandler> logger,
    IAppDbcontext context,
    IIdentityService identityService,
    IUser user
    )
    : IRequestHandler<CreateAssistantCommand, Result<AssistantDto>>
{
    private readonly ILogger<CreateAssistantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly IIdentityService _identityService = identityService;
    private readonly IUser _user = user;

    public async Task<Result<AssistantDto>> Handle(CreateAssistantCommand command, CancellationToken ct)
    {
        // ‏1) الدكتور بس.
        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        // ‏2) العيادة موجودة؟
        var clinic = await _context.Clinics.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic {ClinicId} not found for creating an assistant.", command.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        // ‏3) مساعد واحد نشط لكل عيادة. عدد الموظفين صغير فبنفحص في الذاكرة.
        var activeAssistants = await _context.Employees.AsNoTracking()
            .Where(e => e.Role == Role.Assistant && e.IsActive)
            .ToListAsync(ct);

        if (activeAssistants.Any(e => e.ClinicIds.Contains(command.ClinicId)))
        {
            _logger.LogWarning("Clinic {ClinicId} already has an active assistant.", command.ClinicId);

            return ApplicationErrors.ClinicAlreadyHasAssistant;
        }

        // ‏4) بنحدد الـ Id بنفسنا وبنتحقق من بيانات الموظف الأول (من غير أي أثر جانبي)،
        // ‏عشان لو فيه خطأ نرفض قبل ما نعمل مستخدم في الـ Identity.
        var employeeId = Guid.NewGuid();

        var createEmployeeResult = Employee.Create(
            employeeId,
            command.FirstName,
            command.LastName,
            Role.Assistant,
            new[] { command.ClinicId });

        if (createEmployeeResult.IsError)
        {
            return createEmployeeResult.Errors;
        }

        // ‏5) مستخدم الـ Identity بنفس الـ Id (Employee.Id = UserId).
        var email = command.Email.Trim();

        var createUserResult = await _identityService.CreateUserAsync(
            employeeId.ToString(),
            email,
            command.Password,
            Role.Assistant.ToString());

        if (createUserResult.IsError)
        {
            return createUserResult.Errors;
        }

        // ‏6) حفظ الموظف. لو فشل، بنمسح المستخدم اللي لسه عاملينه (تعويض)، عشان مايفضلش حساب يتيم.
        _context.Employees.Add(createEmployeeResult.Value);

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Saving employee {EmployeeId} failed. Rolling back the identity user.", employeeId);

            await _identityService.DeleteUserAsync(employeeId.ToString());

            throw;
        }

        _logger.LogInformation("Assistant created. Id: {AssistantId}, Clinic: {ClinicId}", employeeId, command.ClinicId);

        var clinicNames = new Dictionary<Guid, string> { [clinic.Id] = clinic.Name! };

        return createEmployeeResult.Value.ToDto(email, clinicNames);
    }
}
