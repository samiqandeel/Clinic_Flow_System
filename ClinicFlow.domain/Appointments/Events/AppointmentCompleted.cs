using ClinicFlow.domain.Common;

namespace ClinicFlow.domain.Appointments.Events
{
    public sealed class AppointmentCompleted : DomainEvent
    {
        public Guid AppointmentId { get; set; }
    }
}
