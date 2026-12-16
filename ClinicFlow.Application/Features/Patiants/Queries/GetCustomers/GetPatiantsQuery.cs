using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Patiants.Queries.GetPatiantById;

public sealed record GetPatiantsQuery : ICachedQuery<Result<List<PatiantDto>>>
{
    public string CacheKey => "patiants";
    public string[] Tags => ["patiants"];

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}