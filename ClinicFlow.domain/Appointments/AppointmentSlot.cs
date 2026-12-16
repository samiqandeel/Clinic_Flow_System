using ClinicFlow.domain.Common.Constants;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.domain.Appointments
{
   
    public readonly record struct AppointmentSlot(int Number, TimeOnly StartTime, TimeOnly EndTime)
    {
        public static Result<AppointmentSlot> FromNumber(int number)
        {
            if (number < 1)
            {
                return AppointmentErrors.NumberInvalid;
            }

            var duration = ClinicFlowConstant.AppointmentDurationMinutes;

            if (number > ClinicFlowConstant.MaxAppointmentsPerDay || number * duration > SessionMinutes)
            {
                return AppointmentErrors.DayIsFull;
            }

            var start = ClinicFlowConstant.SessionStartTime.AddMinutes((number - 1) * duration);
            var end = start.AddMinutes(duration);   // آخر كشف بيعدّي على 00:00 (TimeOnly بيلفّ تلقائي)

            return new AppointmentSlot(number, start, end);
        }

        // طول فترة الكشوفات بالدقايق (17:00 -> 00:00 = 420)
        private static int SessionMinutes
        {
            get
            {
                var s = ClinicFlowConstant.SessionStartTime;
                var e = ClinicFlowConstant.SessionEndTime;
                var minutes = (e.Hour * 60 + e.Minute) - (s.Hour * 60 + s.Minute);
                return minutes <= 0 ? minutes + 24 * 60 : minutes;
            }
        }
    }
}
