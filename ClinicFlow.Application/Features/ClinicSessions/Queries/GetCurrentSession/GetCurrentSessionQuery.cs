using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Features.ClinicSessions.Queries.GetCurrentSession;

public sealed record GetCurrentSessionQuery(Guid ClinicId) : ICachedQuery<Result<ClinicSessionDto>>
{
    public string CacheKey => $"session_current_{ClinicId}";

    // ‏الدقيقة كفاية، لأن أي "التالي" أو بدء أو قفل بيمسح تاج "sessions" فورًا.
    public TimeSpan Expiration => TimeSpan.FromMinutes(1);

    public string[] Tags => ["sessions"];
}
