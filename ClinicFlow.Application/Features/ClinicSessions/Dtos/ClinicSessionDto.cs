using ClinicFlow.domain.Clinics;

namespace ClinicFlow.Application.Features.ClinicSessions.Dtos;

public class ClinicSessionDto
{
    public Guid SessionId { get; set; }
    public Guid ClinicId { get; set; }
    public DateOnly Date { get; set; }
    public int CurrentNumber { get; set; }
    public SessionState State { get; set; }
}
