using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.Application.Features.Clinics.Mappers;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;

public class CreateClinicCommandHandler(
    ILogger<CreateClinicCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    IUser user,
    ClinicRules rules
    )
    : IRequestHandler<CreateClinicCommand, Result<ClinicDto>>
{
    private readonly ILogger<CreateClinicCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly IUser _user = user;
    private readonly ClinicRules _rules = rules;

    public async Task<Result<ClinicDto>> Handle(CreateClinicCommand command, CancellationToken ct)
    {
        var name = command.Name.Trim();
        var city = command.City.Trim();

        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        // ‏مفيش عيادتين بنفس الاسم في نفس المدينة.
        var exists = await _context.Clinics.AnyAsync(
            c => c.Name == name && c.City == city,
            ct);

        if (exists)
        {
            _logger.LogWarning("Clinic creation aborted. Clinic {Name} already exists in {City}.", name, city);

            return ApplicationErrors.ClinicAlreadyExists;
        }

        var createClinicResult = Clinic.Create(
            Guid.NewGuid(),
            name,
            city,
            command.Address.Trim(),
            command.PhoneNumber?.Trim(),
            command.WorkingDays,
            _rules);

        if (createClinicResult.IsError)
        {
            return createClinicResult.Errors;
        }

        _context.Clinics.Add(createClinicResult.Value);

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("clinics", ct);

        _logger.LogInformation("Clinic created successfully. Id: {ClinicId}", createClinicResult.Value.Id);

        return createClinicResult.Value.ToDto();
    }
}
