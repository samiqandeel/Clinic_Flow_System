using ClinicFlow.Application.Common.Interfaces;

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Infrastructure.RealTime;

public sealed class SignalRAppointmentNotifier(
    IHubContext<AppointmentHub> hubContext,
    ILogger<SignalRAppointmentNotifier> logger)
    : IAppointmentrNotifier
{
    private readonly IHubContext<AppointmentHub> _hubContext = hubContext;
    private readonly ILogger<SignalRAppointmentNotifier> _logger = logger;

    public async Task NotifyAppointmentChangedAsync(CancellationToken ct = default)
    {
        try
        {
            // ‏بنبعت إشارة من غير بيانات، وكل واجهة بتطلب البيانات المسموح لها بيها من الـ API.
            await _hubContext.Clients.All.SendAsync(AppointmentHub.AppointmentsChanged, ct);
        }
        catch (Exception ex)
        {
            // ‏البيانات اتحفظت خلاص، ففشل الإشعار مينفعش يفشّل الأمر.
            _logger.LogError(ex, "Failed to broadcast appointment changes.");
        }
    }
}
