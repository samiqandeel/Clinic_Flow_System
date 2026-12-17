using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Assistants.Commands.DeactivateAssistant;

public class DeactivateAssistantCommandHandler(
    ILogger<DeactivateAssistantCommandHandler> logger,
    IAppDbcontext context,
    IUser user
    )
    : IRequestHandler<DeactivateAssistantCommand, Result<Updated>>
{
    private readonly ILogger<DeactivateAssistantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly IUser _user = user;

    public async Task<Result<Updated>> Handle(DeactivateAssistantCommand command, CancellationToken ct)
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
            _logger.LogWarning("Assistant {AssistantId} not found for deactivation.", command.AssistantId);

            return ApplicationErrors.EmployeeNotFound;
        }

        var deactivateResult = assistant.Deactivate();

        if (deactivateResult.IsError)
        {
            return deactivateResult.Errors;
        }

        // ‏نمسح الـ refresh tokens بتاعته، عشان مايجددش توكن جديد.
        // ‏التوكن الحالي (قصير العمر) بيتمنع بردو لأن كل أمر على عيادة بيفحص IsActive.
        var userId = assistant.Id.ToString();

        var tokens = await _context.RefreshTokens
            .Where(t => t.UserId == userId)
            .ToListAsync(ct);

        _context.RefreshTokens.RemoveRange(tokens);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Assistant {AssistantId} deactivated.", command.AssistantId);

        return Result.Updated;
    }
}
