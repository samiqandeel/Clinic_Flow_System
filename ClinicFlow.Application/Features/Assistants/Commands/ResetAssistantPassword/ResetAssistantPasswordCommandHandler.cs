using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Assistants.Commands.ResetAssistantPassword;

public class ResetAssistantPasswordCommandHandler(
    ILogger<ResetAssistantPasswordCommandHandler> logger,
    IAppDbcontext context,
    IIdentityService identityService,
    IUser user
    )
    : IRequestHandler<ResetAssistantPasswordCommand, Result<Updated>>
{
    private readonly ILogger<ResetAssistantPasswordCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly IIdentityService _identityService = identityService;
    private readonly IUser _user = user;

    public async Task<Result<Updated>> Handle(ResetAssistantPasswordCommand command, CancellationToken ct)
    {
        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        // ‏المساعدين بس. كلمة مرور الدكتور مش بتتغير من هنا.
        var assistant = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == command.AssistantId && e.Role == Role.Assistant, ct);

        if (assistant is null)
        {
            _logger.LogWarning("Assistant {AssistantId} not found for password reset.", command.AssistantId);

            return ApplicationErrors.EmployeeNotFound;
        }

        var userId = assistant.Id.ToString();

        var resetResult = await _identityService.ResetPasswordAsync(userId, command.NewPassword);

        if (resetResult.IsError)
        {
            return resetResult.Errors;
        }

        // ‏نمسح الـ refresh tokens عشان الجلسات القديمة تتقفل ويدخل بالكلمة الجديدة.
        var tokens = await _context.RefreshTokens
            .Where(t => t.UserId == userId)
            .ToListAsync(ct);

        _context.RefreshTokens.RemoveRange(tokens);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Password reset for assistant {AssistantId}.", command.AssistantId);

        return Result.Updated;
    }
}
