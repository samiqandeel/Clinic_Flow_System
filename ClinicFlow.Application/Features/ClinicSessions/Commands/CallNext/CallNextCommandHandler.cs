using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CallNext;

public class CallNextCommandHandler(
    ILogger<CallNextCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    IUser user,
    ClinicRules rules

    )
    : IRequestHandler<CallNextCommand, Result<CallNextDto>>
{
    private readonly ILogger<CallNextCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly IUser _user = user;
    private readonly ClinicRules _rules = rules;

    public async Task<Result<CallNextDto>> Handle(CallNextCommand command, CancellationToken ct)
    {
        var access = await _context.EnsureEmployeeCanManageClinicAsync(_user, command.ClinicId, ct);

        if (access.IsError)
        {
            return access.Errors;
        }

        // ‏الجلسة المفتوحة للعيادة (مش جلسة تاريخ النهارده)، عشان الكشف ممكن يعدّي منتصف الليل.
        var session = await _context.ClinicSessions
            .FirstOrDefaultAsync(s => s.ClinicId == command.ClinicId && s.State == SessionState.Open, ct);

        if (session is null)
        {
            _logger.LogWarning("No open session for clinic {ClinicId}.", command.ClinicId);

            return ApplicationErrors.ClinicSessionNotFound;
        }

        var appointments = await _context.Appointments
            .Where(a => a.ClinicId == command.ClinicId && a.Date == session.Date)
            .ToListAsync(ct);

        var outcome = command.MarkCurrentAsNoShow ? CurrentOutcome.NoShow : CurrentOutcome.Completed;

        var callNextResult = session.CallNext(appointments ,_rules ,outcome);

        if (callNextResult.IsError)
        {
            return callNextResult.Errors;
        }

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // ‏مساعدين ضغطوا "التالي" في نفس اللحظة: التاني بيرجعله خطأ تعارض ويحاول تاني.
            _logger.LogWarning("Concurrency conflict while calling next for clinic {ClinicId}.", command.ClinicId);

            return ApplicationErrors.ConcurrencyConflict;
        }

        await _cache.RemoveByTagAsync("sessions", ct);
        await _cache.RemoveByTagAsync("appointments", ct);

        var called = callNextResult.Value.Called;

        if (called is null)
        {
            _logger.LogInformation("Queue finished for clinic {ClinicId}.", command.ClinicId);

            return new CallNextDto
            {
                CurrentNumber = session.CurrentNumber,
                QueueFinished = true,
            };
        }

        var patientName = await _context.Patiants.AsNoTracking()
            .Where(p => p.Id == called.PatientId)
            .Select(p => p.Name)
            .FirstOrDefaultAsync(ct);

        _logger.LogInformation("Clinic {ClinicId}: called number {Number}.", command.ClinicId, called.Number);

        return new CallNextDto
        {
            CurrentNumber = session.CurrentNumber,
            AppointmentId = called.Id,
            PatientName = patientName,
            QueueFinished = false,
        };
    }
}
