using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Appointments;

public sealed record AppointmentSlotRules(
    int DurationMinutes,
    int MaxAppointmentsPerDay,
    TimeOnly SessionStartTime,
    TimeOnly SessionEndTime);

