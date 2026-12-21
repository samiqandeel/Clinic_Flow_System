namespace ClinicFlow.Application.Common.Interfaces;

public interface AppointmentNotifier
{
    Task NotifyAppointmensChangedAsync(CancellationToken ct = default);
}