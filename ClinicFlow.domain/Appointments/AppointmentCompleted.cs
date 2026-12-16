using ClinicFlow.domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Appointments
{
    public sealed class AppointmentCompleted : DomainEvent
    {
        public Guid AppointmentId { get; set; }
    }
}
