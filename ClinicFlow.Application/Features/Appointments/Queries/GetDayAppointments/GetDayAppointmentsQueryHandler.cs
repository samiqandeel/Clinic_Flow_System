using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.Application.Features.Appointments.Mappers;
using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetDayAppointments;

public class GetDayAppointmentsQueryHandler(
    IAppDbcontext context,
    IUser user,
    TimeProvider clock
    )
    : IRequestHandler<GetDayAppointmentsQuery, Result<DayAppointmentsDto>>
{
    private readonly IAppDbcontext _context = context;
    private readonly IUser _user = user;
    private readonly TimeProvider _clock = clock;

    public async Task<Result<DayAppointmentsDto>> Handle(GetDayAppointmentsQuery query, CancellationToken ct)
    {
        var access = await _context.EnsureEmployeeCanManageClinicAsync(_user, query.ClinicId, ct);

        if (access.IsError)
        {
            return access.Errors;
        }

        // ‏اليوم المطلوب: اللي اتبعت، أو يوم الجلسة المفتوحة (ممكن يبقى إمبارح بعد منتصف الليل)، أو النهارده.
        var date = query.Date;

        if (date is null)
        {
            var openSession = await _context.ClinicSessions.AsNoTracking()
                .FirstOrDefaultAsync(s => s.ClinicId == query.ClinicId && s.State == SessionState.Open, ct);

            date = openSession?.Date ?? ClinicClock.Today(_clock);
        }

        var session = await _context.ClinicSessions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.ClinicId == query.ClinicId && s.Date == date, ct);

        var appointments = await _context.Appointments.AsNoTracking()
            .Include(a => a.Patient)
            .Where(a => a.ClinicId == query.ClinicId && a.Date == date)
            .OrderBy(a => a.Number)
            .ToListAsync(ct);

        return new DayAppointmentsDto
        {
            ClinicId = query.ClinicId,
            Date = date.Value,
            Session = session?.State,
            CurrentNumber = session?.CurrentNumber ?? 0,
            Total = appointments.Count,
            Waiting = appointments.Count(a => a.Status == Status.Scheduled),
            InProgress = appointments.Count(a => a.Status == Status.InProgress),
            Completed = appointments.Count(a => a.Status == Status.Completed),
            Missed = appointments.Count(a => a.Status == Status.NoShow || a.Status == Status.Cancelled),
            Items = appointments.ToItemDtos(),
        };
    }
}
