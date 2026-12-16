using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CloseSession;

public class CloseSessionCommandHandler(
    ILogger<CloseSessionCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    IUser user
    )
    : IRequestHandler<CloseSessionCommand, Result<Updated>>
{
    private readonly ILogger<CloseSessionCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly IUser _user = user;

    public async Task<Result<Updated>> Handle(CloseSessionCommand command, CancellationToken ct)
    {
        var access = await _context.EnsureEmployeeCanManageClinicAsync(_user, command.ClinicId, ct);

        if (access.IsError)
        {
            return access.Errors;
        }

        var session = await _context.ClinicSessions
            .FirstOrDefaultAsync(s => s.ClinicId == command.ClinicId && s.State == SessionState.Open, ct);

        if (session is null)
        {
            _logger.LogWarning("No open session to close for clinic {ClinicId}.", command.ClinicId);

            return ApplicationErrors.ClinicSessionNotFound;
        }

        var appointments = await _context.Appointments
            .Where(a => a.ClinicId == command.ClinicId && a.Date == session.Date)
            .ToListAsync(ct);

        // ‏Close بترفض لو فيه مريض جوّه الكشف، واللي لسه مستني بيتعلّم "ما حضرش".
        var closeResult = session.Close(appointments);

        if (closeResult.IsError)
        {
            return closeResult.Errors;
        }

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("sessions", ct);
        await _cache.RemoveByTagAsync("appointments", ct);

        _logger.LogInformation("Session {SessionId} closed for clinic {ClinicId}.", session.Id, command.ClinicId);

        return Result.Updated;
    }
}
