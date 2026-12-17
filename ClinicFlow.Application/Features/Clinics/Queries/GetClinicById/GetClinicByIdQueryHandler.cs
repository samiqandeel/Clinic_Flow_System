using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.    Interfaces;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.Application.Features.Clinics.Mappers;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinicById;

public class GetClinicByIdQueryHandler(
    ILogger<GetClinicByIdQueryHandler> logger,
    IAppDbcontext context
    )
    : IRequestHandler<GetClinicByIdQuery, Result<ClinicDto>>
{
    private readonly ILogger<GetClinicByIdQueryHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;

    public async Task<Result<ClinicDto>> Handle(GetClinicByIdQuery query, CancellationToken ct)
    {
        var clinic = await _context.Clinics.AsNoTracking()
                                   .FirstOrDefaultAsync(c => c.Id == query.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic with id {ClinicId} was not found", query.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        return clinic.ToDto();
    }
}
