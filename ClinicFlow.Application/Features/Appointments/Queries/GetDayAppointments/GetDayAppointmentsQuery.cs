using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetDayAppointments;

// ‏Date اختياري: لو مش متبعت بنستخدم يوم الجلسة المفتوحة، ولو مفيش جلسة بنستخدم النهارده.
public sealed record GetDayAppointmentsQuery(Guid ClinicId, DateOnly? Date = null)
    : IRequest<Result<DayAppointmentsDto>>;
