using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.Application.Features.ClinicSessions.Mappers;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.StartSession;

public class StartSessionCommandHandler(
    ILogger<StartSessionCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    IUser user,
    TimeProvider clock
    )
    : IRequestHandler<StartSessionCommand, Result<ClinicSessionDto>>
{
    private readonly ILogger<StartSessionCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly IUser _user = user;
    private readonly TimeProvider _clock = clock;

    public async Task<Result<ClinicSessionDto>> Handle(StartSessionCommand command, CancellationToken ct)
    {
        var access = await _context.EnsureEmployeeCanManageClinicAsync(_user, command.ClinicId, ct);

        if (access.IsError)
        {
            return access.Errors;
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == command.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic {ClinicId} not found for starting a session.", command.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        var today = ClinicClock.Today(_clock);

        // ‏جلسات العيادة المفتوحة + جلسة النهارده (لو اتبدأت قبل كده).
        var sessions = await _context.ClinicSessions
            .Where(s => s.ClinicId == command.ClinicId && (s.State == SessionState.Open || s.Date == today))
            .ToListAsync(ct);

        // ‏أي جلسة قديمة المساعد نسي يقفلها بتتقفل أوتوماتيك قبل ما نبدأ الجديدة.
        foreach (var forgotten in sessions.Where(s => s.State == SessionState.Open && s.Date < today))
        {
            var forgottenAppointments = await _context.Appointments
                .Where(a => a.ClinicId == command.ClinicId && a.Date == forgotten.Date)
                .ToListAsync(ct);

            var forceCloseResult = forgotten.ForceClose(forgottenAppointments);

            if (forceCloseResult.IsError)
            {
                return forceCloseResult.Errors;
            }

            _logger.LogInformation("Forgotten session {SessionId} ({Date}) was closed automatically.", forgotten.Id, forgotten.Date);
        }

        var startSessionResult = ClinicSession.Start(Guid.NewGuid(), clinic, today, _clock, sessions);

        if (startSessionResult.IsError)
        {
            return startSessionResult.Errors;
        }

        _context.ClinicSessions.Add(startSessionResult.Value);

        // ‏SaveChanges واحدة: قفل الجلسات القديمة وبداية الجديدة ينجحوا مع بعض أو يفشلوا مع بعض.
        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("sessions", ct);
        await _cache.RemoveByTagAsync("appointments", ct);

        _logger.LogInformation("Session started. Id: {SessionId}, Clinic: {ClinicId}", startSessionResult.Value.Id, command.ClinicId);

        return startSessionResult.Value.ToDto();
    }
}
