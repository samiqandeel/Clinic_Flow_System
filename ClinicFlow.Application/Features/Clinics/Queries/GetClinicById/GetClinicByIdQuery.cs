using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinicById;

public sealed record GetClinicByIdQuery(Guid ClinicId) : ICachedQuery<Result<ClinicDto>>
{
    public string CacheKey => $"clinic_{ClinicId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["clinics"];
}
