using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Patiants.Commands.RemovePatiant;

public class RemovePatiantCommandHandler(
    ILogger<RemovePatiantCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache
    )
    : IRequestHandler<RemovePatiantCommand, Result<Deleted>>
{
    private readonly ILogger<RemovePatiantCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<Deleted>> Handle(RemovePatiantCommand command, CancellationToken ct)
    {
        var patient = await _context.Patiants
            .FirstOrDefaultAsync(p => p.Id == command.PatiantId, ct);

        if (patient is null)
        {
            _logger.LogWarning("Patiant with id {PatiantId} not found for deletion.", command.PatiantId);
            return ApplicationErrors.PatientNotFound;
        }

        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.PatientId == command.PatiantId, ct);

        if (hasAppointments)
        {
            _logger.LogWarning("Patiant {PatiantId} cannot be deleted because he has appointments.", command.PatiantId);
            return ApplicationErrors.CannotDeletePatientWithAppointments;
        }

        _context.Patiants.Remove(patient);

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("patiants", ct);

        _logger.LogInformation("Patiant {PatiantId} deleted successfully.", command.PatiantId);

        return Result.Deleted;
    }
}