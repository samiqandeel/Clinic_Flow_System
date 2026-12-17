using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.Commands.CancelAppointment;

public class CancelAppointmentCommandHandler(
    ILogger<CancelAppointmentCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache
    )
    : IRequestHandler<CancelAppointmentCommand, Result<Updated>>
{
    private readonly ILogger<CancelAppointmentCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<Updated>> Handle(CancelAppointmentCommand command, CancellationToken ct)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == command.AppointmentId, ct);

        if (appointment is null)
        {
            _logger.LogWarning("Appointment {AppointmentId} not found for cancellation.", command.AppointmentId);

            return ApplicationErrors.AppointmentNotFound;
        }

        // ‏الإلغاء قاعدة دومين: الحجز المستني بس. مفيش مسح للصف عشان أرقام الدور وسجل الكشوفات.
        var cancelResult = appointment.Cancel();

        if (cancelResult.IsError)
        {
            return cancelResult.Errors;
        }

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("appointments", ct);

        _logger.LogInformation("Appointment {AppointmentId} cancelled.", command.AppointmentId);

        return Result.Updated;
    }
}
