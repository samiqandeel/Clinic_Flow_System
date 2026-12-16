using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.Application.Features.Assistants.Mappers;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Assistants.Queries.GetAssistants;

public class GetAssistantQueryHandler(IAppDbcontext context)
    : IRequestHandler<GetAssistantQuery, Result<List<AssistantDto>>>
{
    private readonly IAppDbcontext _context = context;

    public async Task<Result<List<AssistantDto>>> Handle(GetAssistantQuery request, CancellationToken ct)
    {
        var Assistants = await _context.Employees.AsNoTracking().Where(e => e.Role == Role.Assistant).ToListAsync(ct);
        return Assistants.ToDtos();
    }
}