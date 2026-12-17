using ClinicFlow.domain.Clinics;

namespace ClinicFlow.Application.Features.Appointments.Dtos;

public class DayAppointmentsDto
{
    public Guid ClinicId { get; set; }
    public DateOnly Date { get; set; }

    public SessionState? Session { get; set; }
    public int CurrentNumber { get; set; }

    public int Total { get; set; }
    public int Waiting { get; set; }
    public int InProgress { get; set; }
    public int Completed { get; set; }
    public int Missed { get; set; }     // ‏ما حضرش + ملغي

    public List<DayAppointmentItemDto> Items { get; set; } = [];
}
