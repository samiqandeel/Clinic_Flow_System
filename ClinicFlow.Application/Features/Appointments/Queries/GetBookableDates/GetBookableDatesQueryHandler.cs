using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Constants;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetBookableDates;

public class GetBookableDatesQueryHandler(
    ILogger<GetBookableDatesQueryHandler> logger,
    IAppDbcontext context,
    TimeProvider clock,
    ClinicRules rules
    )
    : IRequestHandler<GetBookableDatesQuery, Result<List<BookableDateDto>>>
{
    private readonly ILogger<GetBookableDatesQueryHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly TimeProvider _clock = clock;
    private readonly ClinicRules _rules = rules;

    public async Task<Result<List<BookableDateDto>>> Handle(GetBookableDatesQuery query, CancellationToken ct)
    {
        var clinic = await _context.Clinics.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic with id {ClinicId} was not found", query.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        var today = ClinicClock.Today(_clock);

        // ‏تواريخ الجلسات اللي اتفتحت أو اتقفلت: الدومين بيستبعدها من التواريخ المتاحة.
        var sessionDates = await _context.ClinicSessions.AsNoTracking()
            .Where(s => s.ClinicId == query.ClinicId && s.Date >= today)
            .Select(s => s.Date)
            .ToListAsync(ct);
        // NextBookableDates => the domain logic to get the next bookable dates based on the clinic's schedule and existing sessions.
        var dates = clinic.NextBookableDates(sessionDates, _clock).ToList();

        // ‏آخر رقم اتحجز لكل تاريخ (شامل الملغي).
        var lastNumbers = await _context.Appointments.AsNoTracking()
            .Where(a => a.ClinicId == query.ClinicId && dates.Contains(a.Date))
            .GroupBy(a => a.Date)
            .Select(g => new { Date = g.Key, Last = g.Max(a => a.Number) })
            .ToDictionaryAsync(x => x.Date, x => x.Last, ct);

        var result = new List<BookableDateDto>();

        foreach (var date in dates)
        {
            var last = lastNumbers.GetValueOrDefault(date, 0);
            var expectedNumber = last + 1;

            // ‏لو الرقم المتوقع تعدّى طاقة اليوم، الدومين بيرجّع DayIsFull.
            var slot = AppointmentSlot.FromNumber(expectedNumber ,_rules);

            result.Add(new BookableDateDto
            {
                Date = date,
                ExpectedNumber = expectedNumber,
                ExpectedTime = slot.IsError ? null : slot.Value.StartTime,
                AvailableSlots = Math.Max(0, _rules.MaxAppointmentsPerDay - last),
                IsFull = slot.IsError,
            });
        }

        return result;
    }
}
