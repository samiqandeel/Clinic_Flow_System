using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.Application.Features.Assistants.Mappers;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Assistants.Queries.GetAssistants;

public class GetAssistantQueryHandler(
    IAppDbcontext context,
    IIdentityService identityService,
    IUser user
    )
    : IRequestHandler<GetAssistantQuery, Result<List<AssistantDto>>>
{
    private readonly IAppDbcontext _context = context;
    private readonly IIdentityService _identityService = identityService;
    private readonly IUser _user = user;

    public async Task<Result<List<AssistantDto>>> Handle(GetAssistantQuery request, CancellationToken ct)
    {
        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        // ‏كل المساعدين (النشطين والموقوفين) عشان الدكتور يقدر يفعّل الموقوف.
        var assistants = await _context.Employees.AsNoTracking()
            .Where(e => e.Role == Role.Assistant)
            .OrderBy(e => e.FirstName)
            .ToListAsync(ct);

        var userIds = assistants.Select(a => a.Id.ToString()).ToList();
        var emails = await _identityService.GetUserEmailsAsync(userIds);

        var clinicNames = await _context.Clinics.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name!, ct);

        return assistants.ToDtos(emails, clinicNames);
    }
}
