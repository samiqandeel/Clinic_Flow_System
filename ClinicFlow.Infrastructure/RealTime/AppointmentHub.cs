using Microsoft.AspNetCore.SignalR;

namespace ClinicFlow.Infrastructure.RealTime;

/// <summary>
/// ‏نقطة الاتصال اللي المرضى والموظفين بيتوصلوا بيها عشان يستقبلوا التحديثات.
/// ‏مفيهوش أي method لأن الاتصال في اتجاه واحد: من السيرفر للعميل.
/// </summary>
public sealed class AppointmentHub : Hub
{
    public const string Url = "/hubs/appointments";

    // ‏اسم الحدث اللي الواجهة بتسمعه.
    public const string AppointmentsChanged = "AppointmentsChanged";
}
