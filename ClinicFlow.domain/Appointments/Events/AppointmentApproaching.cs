using ClinicFlow.domain.Common;

namespace ClinicFlow.domain.Appointments.Events;

public sealed class AppointmentApproaching(Guid appointmentId, int patientsAhead) : DomainEvent
{
    public Guid AppointmentId { get; } = appointmentId;
    public int PatientsAhead { get; } = patientsAhead;
}