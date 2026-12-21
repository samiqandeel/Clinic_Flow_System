
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments.Events;
using MediatR;

namespace ClinicFlow.Application.Features.Appointments.EventHandlers;

public sealed class AppointmentCollectionModifiedEventHandler(IAppointmentrNotifier notifier)
        : INotificationHandler<AppointmentCollectionModified>
{
    private readonly IAppointmentrNotifier _notifier = notifier;

    public Task Handle(AppointmentCollectionModified notification, CancellationToken ct) =>
        _notifier.NotifyAppointmentChangedAsync(ct);
}