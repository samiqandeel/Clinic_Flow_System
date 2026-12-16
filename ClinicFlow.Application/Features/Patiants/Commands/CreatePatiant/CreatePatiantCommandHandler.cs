using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.Application.Features.Patiants.Mappers;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Patiants;
using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Patiants.Commands.CreatePatiant;

public class CreatePatiantCommandHandler(
    ILogger<CreatePatiantCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache
    )
    : IRequestHandler<CreatePatiantCommand, Result<PatiantDto>>
{
    private readonly ILogger<CreatePatiantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<PatiantDto>> Handle(CreatePatiantCommand command, CancellationToken ct)
    {
        var phone = command.PhoneNumber;

        var exists = await _context.Patiants.AnyAsync(
            c => c.PhoneNumber! == phone,
            ct);

        if (exists)
        {
            _logger.LogWarning("patiant creation aborted. phone already exists.");

            return ApplicationErrors.PatientPhoneNumberAlreadyExists;
        }




        var createPatiantResult = Patiant.Create(
            Guid.NewGuid(),
            command.Name.Trim(),
            command.PhoneNumber.Trim());

        if (createPatiantResult.IsError)
        {
            return createPatiantResult.Errors;
        }
        
        _context.Patiants.Add(createPatiantResult.Value);

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("patiants", ct);

        var customer = createPatiantResult.Value;

        _logger.LogInformation("Patiant created successfully. Id: {patiantId}", createPatiantResult.Value.Id);

        return customer.ToDto();
    }
}