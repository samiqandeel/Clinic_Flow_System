using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.EventHandlers;

public sealed class SendAppointmentApproachingSmsHandler(
    INotificationService notificationService,
    IAppDbcontext context,
    ILogger<SendAppointmentApproachingSmsHandler> logger)
        : INotificationHandler<AppointmentApproaching>
{
    private readonly INotificationService _notificationService = notificationService;
    private readonly IAppDbcontext _context = context;
    private readonly ILogger<SendAppointmentApproachingSmsHandler> _logger = logger;

    public async Task Handle(AppointmentApproaching notification, CancellationToken ct)
    {
        var info = await _context.Appointments.AsNoTracking()
            .Where(a => a.Id == notification.AppointmentId)
            .Select(a => new { a.Number, a.Patient.PhoneNumber, ClinicName = a.Clinic.Name })
            .FirstOrDefaultAsync(ct);

        if (info is null)
        {
            _logger.LogError("Appointment {AppointmentId} not found for SMS.", notification.AppointmentId);
            return;
        }

        var message = $"عيادة {info.ClinicName}: فاضل {notification.PatientsAhead} قبلك. دورك رقم {info.Number}، اتحرك للعيادة.";

        try
        {
            await _notificationService.SendSmsAsync(info.PhoneNumber!, message, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS for appointment {AppointmentId}.", notification.AppointmentId);
        }
    }
}