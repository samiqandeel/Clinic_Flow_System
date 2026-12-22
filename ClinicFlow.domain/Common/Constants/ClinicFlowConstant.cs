namespace ClinicFlow.domain.Common.Constants
{
    public static class ClinicFlowConstant
    {
        public const string UserSystem = "System";

        // ---- Appointment rules ----
        public const int AppointmentDurationMinutes = 10;   // مدة الكشف الواحد
        public const int MaxAppointmentsPerDay = 42;        // أقصى عدد كشوفات في اليوم لكل عيادة
        public const int UpcomingDatesShown = 2;        

        // بداية ونهاية الكشوفات اليومية (وقت فقط، بدون تاريخ ولا offset)
        public static readonly TimeOnly SessionStartTime = new(17, 0);  // 5 PM
        public static readonly TimeOnly SessionEndTime = new(0, 0);     // 12 AM (منتصف الليل)

        // ---- Clinic rules ----
        public const DayOfWeek WeeklyHoliday = DayOfWeek.Friday;

        // التوقيت المحلي للعيادات (بيشتغل على Windows و Linux في .NET 6+)
        public const string ClinicTimeZoneId = "Africa/Cairo";

        // ---- Notifications rules ----
        public const int NotifyWhenPatientsAhead = 5;
    }
}
