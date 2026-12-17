using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Assistants.Commands.ActivateAssistant;

public class ActivateAssistantCommandHandler(
    ILogger<ActivateAssistantCommandHandler> logger,
    IAppDbcontext context,
    IUser user
    )
    : IRequestHandler<ActivateAssistantCommand, Result<Updated>>
{
    private readonly ILogger<ActivateAssistantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly IUser _user = user;

    public async Task<Result<Updated>> Handle(ActivateAssistantCommand command, CancellationToken ct)
    {
        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        var assistant = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == command.AssistantId && e.Role == Role.Assistant, ct);

        if (assistant is null)
        {
            _logger.LogWarning("Assistant {AssistantId} not found for activation.", command.AssistantId);

            return ApplicationErrors.EmployeeNotFound;
        }

        if (assistant.IsActive)
        {
            return Result.Updated;   // ‏مفعّل أصلًا
        }

        // ‏مساعد واحد نشط لكل عيادة: لو فيه مساعد تاني نشط على نفس العيادة، مينفعش نفعّل ده.
        var assistantId = assistant.Id;

        var otherActive = await _context.Employees.AsNoTracking()
            .Where(e => e.Role == Role.Assistant && e.IsActive && e.Id != assistantId)
            .ToListAsync(ct);

        if (otherActive.Any(o => o.ClinicIds.Any(c => assistant.ClinicIds.Contains(c))))
        {
            _logger.LogWarning("Assistant {AssistantId} cannot be activated: clinic already has an active assistant.", command.AssistantId);

            return ApplicationErrors.ClinicAlreadyHasAssistant;
        }

        assistant.Activate();

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Assistant {AssistantId} activated.", command.AssistantId);

        return Result.Updated;
    }
}
