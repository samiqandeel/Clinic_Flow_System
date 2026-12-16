using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.Application.Features.Patiants.Mappers;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Patiants.Queries.GetPatiantById;

public class GetPatiantByIdQueryHandler(
    ILogger<GetPatiantByIdQueryHandler> logger,
    IAppDbcontext context
    )
    : IRequestHandler<GetPatiantByIdQuery, Result<PatiantDto>>
{
    private readonly ILogger<GetPatiantByIdQueryHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;

    public async Task<Result<PatiantDto>> Handle(GetPatiantByIdQuery query, CancellationToken ct)
    {
        var patiant = await _context.Patiants.AsNoTracking()
                                     .FirstOrDefaultAsync(p => p.Id == query.PatiantId, ct);

        if (patiant is null)
        {
            _logger.LogWarning("Patiant with id {PatiantId} was not found", query.PatiantId);

            return ApplicationErrors.PatientNotFound;
                
        }

        return patiant.ToDto();
    }
}