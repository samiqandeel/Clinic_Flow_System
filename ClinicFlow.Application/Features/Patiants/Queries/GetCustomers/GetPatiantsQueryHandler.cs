
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.Application.Features.Patiants.Mappers;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Patiants.Queries.GetPatiantById;

public class GetPatiantsQueryHandler(IAppDbcontext context
    )
    : IRequestHandler<GetPatiantsQuery, Result<List<PatiantDto>>>
{
    private readonly IAppDbcontext _context = context;

    public async Task<Result<List<PatiantDto>>> Handle(GetPatiantsQuery query, CancellationToken ct)
    {
        var customers = await _context.Patiants.AsNoTracking().ToListAsync(ct);

        return customers.ToDtos();
    }
}