using ClinicFlow.domain.Appointments;

namespace ClinicFlow.Application.Features.Appointments.Dtos;

// ‏صف واحد في قايمة اليوم (للمساعد والدكتور).
public class DayAppointmentItemDto
{
    public Guid AppointmentId { get; set; }
    public int Number { get; set; }
    public TimeOnly StartTime { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Status Status { get; set; }
}
