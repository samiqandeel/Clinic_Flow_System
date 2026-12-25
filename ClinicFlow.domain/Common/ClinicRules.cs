using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common;

public sealed record ClinicRules(
    int AppointmentDurationMinutes,
    int MaxAppointmentsPerDay,
    TimeOnly SessionStartTime,
    TimeOnly SessionEndTime,
    int NotifyWhenPatientsAhead,
    DayOfWeek WeeklyHoliday)
{
    // ‏لو النهاية قبل البداية أو عندها، يبقى اليوم بيعدّي منتصف الليل.
    public int SessionMinutes
    {
        get
        {
            var minutes = (int)(SessionEndTime.ToTimeSpan() - SessionStartTime.ToTimeSpan()).TotalMinutes;
            return minutes <= 0 ? minutes + 24 * 60 : minutes;
        }
    }
}
