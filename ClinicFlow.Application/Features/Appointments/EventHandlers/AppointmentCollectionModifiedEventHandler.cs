
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments.Events;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;

namespace ClinicFlow.Application.Features.Appointments.EventHandlers;

public sealed class AppointmentCollectionModifiedEventHandler(IAppointmentrNotifier notifier, HybridCache cache)
        : INotificationHandler<AppointmentCollectionModified>
{
    private readonly IAppointmentrNotifier _notifier = notifier;
    private readonly HybridCache _cache = cache;


    public async Task Handle(AppointmentCollectionModified notification, CancellationToken ct)
    {
        await _cache.RemoveByTagAsync("sessions", ct);
        await _cache.RemoveByTagAsync("appointments", ct);
        await _notifier.NotifyAppointmentChangedAsync(ct);
    }
}