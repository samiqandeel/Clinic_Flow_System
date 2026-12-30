using System.ComponentModel.DataAnnotations;

using ClinicFlow.domain.Common;

namespace ClinicFlow.Infrastructure.Settings;

public sealed class ClinicSettings
{
    public const string SectionName = "ClinicSettings";

    [Range(1, 240)] public int AppointmentDurationMinutes { get; init; }
    [Range(1, 500)] public int MaxAppointmentsPerDay { get; init; }
    public TimeOnly SessionStartTime { get; init; }
    public TimeOnly SessionEndTime { get; init; }
    [Range(1, 50)] public int NotifyWhenPatientsAhead { get; init; }
    [Required] public DayOfWeek? WeeklyHoliday { get; init; }
    public string CorsPolicyName { get; set; } = default!;
    public string[] AllowedOrigins { get; set; } = default!;

    public ClinicRules ToRules() => 
        new(
               AppointmentDurationMinutes, MaxAppointmentsPerDay,
               SessionStartTime, SessionEndTime,
               NotifyWhenPatientsAhead, WeeklyHoliday!.Value
        );
}