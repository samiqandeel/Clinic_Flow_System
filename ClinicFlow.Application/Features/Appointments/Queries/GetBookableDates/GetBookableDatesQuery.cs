using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetBookableDates;

public sealed record GetBookableDatesQuery(Guid ClinicId) : ICachedQuery<Result<List<BookableDateDto>>>
{
    public string CacheKey => $"bookable_dates_{ClinicId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(1);

    public string[] Tags => ["appointments", "sessions"];
}
