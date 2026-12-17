using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetAppointmentById;

public sealed record GetAppointmentByIdQuery(Guid AppointmentId) : ICachedQuery<Result<AppointmentDto>>
{
    public string CacheKey => $"appointment_{AppointmentId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(1);

    public string[] Tags => ["appointments"];
}
