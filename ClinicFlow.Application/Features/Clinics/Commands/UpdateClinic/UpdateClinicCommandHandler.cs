using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Clinics.Commands.UpdateClinic;

public class UpdateClinicCommandHandler(
    ILogger<UpdateClinicCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    TimeProvider clock
    )
    : IRequestHandler<UpdateClinicCommand, Result<Updated>>
{
    private readonly ILogger<UpdateClinicCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly TimeProvider _clock = clock;

    public async Task<Result<Updated>> Handle(UpdateClinicCommand command, CancellationToken ct)
    {
        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == command.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic {ClinicId} not found for update.", command.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        var name = command.Name.Trim();
        var city = command.City.Trim();

        // ‏نفس قاعدة الإنشاء، بس بنستثني العيادة نفسها.
        var duplicate = await _context.Clinics.AnyAsync(
            c => c.Id != command.ClinicId && c.Name == name && c.City == city,
            ct);

        if (duplicate)
        {
            _logger.LogWarning("Clinic update aborted. Clinic {Name} already exists in {City}.", name, city);

            return ApplicationErrors.ClinicAlreadyExists;
        }

        // ‏تعديل الاسم والعنوان والتليفون مسموح دايمًا.
        // ‏تعديل أيام العمل ممنوع لو فيه حجوزات مستنية، لأنها ممكن تقع في يوم العيادة مبقتش بتشتغل فيه.
        var daysChanged = !clinic.WorkingDays.ToHashSet().SetEquals(command.WorkingDays);

        if (daysChanged)
        {
            var today = ClinicClock.Today(_clock);

            var hasScheduled = await _context.Appointments.AnyAsync(
                a => a.ClinicId == command.ClinicId
                     && a.Status == Status.Scheduled
                     && a.Date >= today,
                ct);

            if (hasScheduled)
            {
                _logger.LogWarning("Clinic {ClinicId} working days cannot change: scheduled appointments exist.", command.ClinicId);

                return ApplicationErrors.ClinicHasScheduledAppointments;
            }
        }

        var updateClinicResult = clinic.Update(
            name,
            city,
            command.Address.Trim(),
            command.PhoneNumber?.Trim(),
            command.WorkingDays);

        if (updateClinicResult.IsError)
        {
            return updateClinicResult.Errors;
        }

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("clinics", ct);

        return Result.Updated;
    }
}
