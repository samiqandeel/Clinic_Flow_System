using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.Application.Common.Interfaces
{
    public interface IClinicFlowSettings
    {
        int AppointmentDurationMinutes { get; }

        int MaxAppointmentsPerDay { get; }

        int UpcomingDatesShown { get; }

        TimeOnly SessionStartTime { get; }

        TimeOnly SessionEndTime { get; }

        DayOfWeek WeeklyHoliday { get; }

        string ClinicTimeZoneId { get; }

        int NotifyWhenPatientsAhead { get; }
    }
}
