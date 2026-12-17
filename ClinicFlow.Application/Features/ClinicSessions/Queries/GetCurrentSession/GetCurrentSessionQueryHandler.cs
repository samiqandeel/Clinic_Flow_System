using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.Application.Features.ClinicSessions.Mappers;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.ClinicSessions.Queries.GetCurrentSession;

public class GetCurrentSessionQueryHandler(
    ILogger<GetCurrentSessionQueryHandler> logger,
    IAppDbcontext context
    )
    : IRequestHandler<GetCurrentSessionQuery, Result<ClinicSessionDto>>
{
    private readonly ILogger<GetCurrentSessionQueryHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;

    public async Task<Result<ClinicSessionDto>> Handle(GetCurrentSessionQuery query, CancellationToken ct)
    {
        var session = await _context.ClinicSessions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.ClinicId == query.ClinicId && s.State == SessionState.Open, ct);

        if (session is null)
        {
            // ‏مش خطأ حقيقي: معناه إن الكشف لسه ما بدأش. الواجهة تعرضها "لسه ما بدأش".
            _logger.LogInformation("No open session for clinic {ClinicId}.", query.ClinicId);

            return ApplicationErrors.ClinicSessionNotFound;
        }

        return session.ToDto();
    }
}
