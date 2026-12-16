namespace ClinicFlow.Application.Common.Interfaces;

public interface IAppointmentrNotifier
{
    Task NotifyAppointmentChangedAsync(CancellationToken ct = default);
}