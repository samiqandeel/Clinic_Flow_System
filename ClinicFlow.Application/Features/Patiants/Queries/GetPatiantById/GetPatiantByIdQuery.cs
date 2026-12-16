using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Patiants.Queries.GetPatiantById;

public sealed record GetPatiantByIdQuery(Guid PatiantId) : ICachedQuery<Result<PatiantDto>>
{
    public string CacheKey => $"patiant_{PatiantId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["patiants"];
}