using ClinicFlow.domain.Common.Constants;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Common;

namespace ClinicFlow.domain.Appointments
{
   
    public readonly record struct AppointmentSlot(int Number, TimeOnly StartTime, TimeOnly EndTime)
    {
        public static Result<AppointmentSlot> FromNumber(int number, ClinicRules rules)
        {
            if (number < 1)
            {
                return AppointmentErrors.NumberInvalid;
            }

            var duration = rules.AppointmentDurationMinutes;

            if (number > rules.MaxAppointmentsPerDay || number * duration > rules.SessionMinutes)
            {
                return AppointmentErrors.DayIsFull;
            }

            var start = rules.SessionStartTime.AddMinutes((number - 1) * duration);
            var end = start.AddMinutes(duration);   // آخر كشف بيعدّي على 00:00 (TimeOnly بيلفّ تلقائي)

            return new AppointmentSlot(number, start, end);
        }

    }
}
