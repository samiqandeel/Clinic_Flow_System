using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.Assistants.Queries.GetAssistants;

public sealed record GetAssistantQuery() : ICachedQuery<Result<List<AssistantDto>>>
{
    public string CacheKey => $"Assistants";
    public string[] Tags => ["Assistants"];

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}