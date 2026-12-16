using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.Application.Features.Clinics.Mappers;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinics;

public class GetClinicsQueryHandler(IAppDbcontext context)
    : IRequestHandler<GetClinicsQuery, Result<List<ClinicDto>>>
{
    private readonly IAppDbcontext _context = context;

    public async Task<Result<List<ClinicDto>>> Handle(GetClinicsQuery query, CancellationToken ct)
    {
        var clinics = await _context.Clinics.AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        return clinics.ToDtos();
    }
}
