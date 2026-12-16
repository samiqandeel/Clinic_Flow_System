using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinics;

public sealed record GetClinicsQuery : ICachedQuery<Result<List<ClinicDto>>>
{
    public string CacheKey => "clinics";
    public string[] Tags => ["clinics"];

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}
