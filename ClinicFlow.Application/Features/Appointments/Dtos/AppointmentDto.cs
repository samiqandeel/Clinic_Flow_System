using ClinicFlow.domain.Appointments;

namespace ClinicFlow.Application.Features.Appointments.Dtos;

public class AppointmentDto
{
    public Guid AppointmentId { get; set; }
    public Guid ClinicId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int Number { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public Status Status { get; set; }
}
