
using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Patiants.Commands.UpdatePatiant;

public class UpdatePatiantCommandHandler(
    ILogger<UpdatePatiantCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache
    )
    : IRequestHandler<UpdatePatiantCommand, Result<Updated>>
{
    private readonly ILogger<UpdatePatiantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<Updated>> Handle(UpdatePatiantCommand command, CancellationToken ct)
    {
        var patiant = await _context.Patiants
             .FirstOrDefaultAsync(rt => rt.Id == command.PatiantId, ct);

        if (patiant is null)
        {
            _logger.LogWarning("Patiant {PatiantId} not found for update.", command.PatiantId);

            return ApplicationErrors.PatientNotFound;
        }

        var phoneTaken = await _context.Patiants.AnyAsync(
            p => p.PhoneNumber == command.PhoneNumber && p.Id != command.PatiantId, ct);

        if (phoneTaken)
        {
            return ApplicationErrors.PatientPhoneNumberAlreadyExists;
        }

        var updateCustomerResult = patiant.Update(command.Name.Trim(), command.PhoneNumber);

        if (updateCustomerResult.IsError)
        {
            return updateCustomerResult.Errors;
        }


        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("patiants", ct);

        return Result.Updated;
    }
}