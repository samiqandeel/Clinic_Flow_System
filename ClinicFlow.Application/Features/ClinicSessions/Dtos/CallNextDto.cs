namespace ClinicFlow.Application.Features.ClinicSessions.Dtos;

public class CallNextDto
{
    // ‏الدور الحالي بعد الضغط على "التالي" (ده اللي بيظهر للمرضى).
    public int CurrentNumber { get; set; }

    // ‏المريض اللي اتنادى عليه. null لو الطابور خلص.
    public Guid? AppointmentId { get; set; }
    public string? PatientName { get; set; }

    // ‏true لو مفيش حد مستني. الواجهة تعرض للمساعد رسالة "الحجوزات خلصت".
    public bool QueueFinished { get; set; }
}
