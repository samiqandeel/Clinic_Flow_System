
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments.Events;
using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.EventHandlers;

public sealed class SendAppointmentCompletedEmailHandler(INotificationService notificationService,
                                          IAppDbcontext context,
                                          ILogger<SendAppointmentCompletedEmailHandler> logger)
        : INotificationHandler<AppointmentCompleted>
{
    private readonly INotificationService _notificationService = notificationService;
    private readonly IAppDbcontext _context = context;
    private readonly ILogger<SendAppointmentCompletedEmailHandler> _logger = logger;

    public async Task Handle(AppointmentCompleted notification, CancellationToken ct)
    {
        var appointment = await _context.Appointments
                        .Include(a => a.Patient!)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(w => w.Id == notification.AppointmentId, ct);

        if (appointment is null)
        {
            _logger.LogError("Appointment with Id '{AppointmentId}' does not exist.", notification.AppointmentId);
            return;
        }

        await _notificationService.SendSmsAsync(appointment.Patient?.PhoneNumber!, ct);
    }
}