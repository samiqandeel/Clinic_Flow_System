using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Constants;
using ClinicFlow.domain.Common.Results;
using System.Data;

namespace ClinicFlow.domain.Clinics
{
    public sealed class Clinic : AuditableEntity
    {
        public string? Name { get; private set; }
        public string? City { get; private set; }
        public string? Address { get; private set; }
        public string? PhoneNumber { get; private set; }

        private readonly List<DayOfWeek> _workingDays = [];
        public IReadOnlyList<DayOfWeek> WorkingDays => _workingDays.AsReadOnly();

        // Navigation property
        private readonly List<Appointment> _appointments = [];
        public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();

        private Clinic() { }

        private Clinic(Guid id, string name, string city, string address, string? phoneNumber, IEnumerable<DayOfWeek> workingDays)
            : base(id)
        {
            Name = name;
            City = city;
            Address = address;
            PhoneNumber = phoneNumber;
            _workingDays.AddRange(workingDays);
        }

        public static Result<Clinic> Create(
            Guid id, string? name, string? city, string? address, string? phoneNumber, IReadOnlyCollection<DayOfWeek>? workingDays,  ClinicRules rules)
        {
            if (id == Guid.Empty) return ClinicError.IdRequired;
            if (string.IsNullOrWhiteSpace(name)) return ClinicError.NameRequired;
            if (string.IsNullOrWhiteSpace(city)) return ClinicError.CityRequired;
            if (string.IsNullOrWhiteSpace(address)) return ClinicError.AddressRequired;
            if (ValidateWorkingDays(workingDays , rules.WeeklyHoliday) is { } error) return error;

            return new Clinic(id, name, city, address, phoneNumber, workingDays!);
        }

        public Result<Updated> Update(
            string? name, string? city, string? address, string? phoneNumber, IReadOnlyCollection<DayOfWeek>? workingDays , ClinicRules rules)
        {
            if (string.IsNullOrWhiteSpace(name)) return ClinicError.NameRequired;
            if (string.IsNullOrWhiteSpace(city)) return ClinicError.CityRequired;
            if (string.IsNullOrWhiteSpace(address)) return ClinicError.AddressRequired;
            if (ValidateWorkingDays(workingDays, rules.WeeklyHoliday) is { } error) return error;

            Name = name;
            City = city;
            Address = address;
            PhoneNumber = phoneNumber;

            _workingDays.Clear();
            _workingDays.AddRange(workingDays!);

            return Result.Updated;
        }

        public bool IsWorkingDay(DateOnly date) => _workingDays.Contains(date.DayOfWeek);

        /// <summary>
        /// ‏بيحجز كشف جديد. الدور الجديد = context.LastNumberOfDay + 1.
        /// ‏أول ما جلسة اليوم تتفتح، الحجز فيه بيتقفل على الكل: المريض والمساعد.
        /// </summary>
        public Result<Appointment> BookAppointment(
            Guid appointmentId,
            Guid patientId,
            DateOnly date,
            BookingContext context,
            ClinicRules rules,  
            TimeProvider clock,
            string? notes = null)
        {
            if (!IsWorkingDay(date)) return AppointmentErrors.ClinicNotWorkingDay;
            if (context.SessionStartedForDate) return AppointmentErrors.SessionStarted;

            return Appointment.Create(appointmentId, patientId, Id, date, context.LastNumberOfDay + 1, rules, notes, clock);
        }

        /// <summary>
        /// ‏المواعيد اللي بتظهر للمريض: أقرب يومين عمل ليهم جلسة ما اتفتحتش.
        /// ‏sessionDates = تواريخ الجلسات اللي اتفتحت أو اتقفلت (الـ Application بتجيبها).
        /// ‏مثال: عيادة أحد وخميس، وجلسة الأحد اتفتحت -> الخميس ده، وبعده الأحد اللي بعده.
        /// </summary>
        public IReadOnlyList<DateOnly> NextBookableDates(IReadOnlyCollection<DateOnly> sessionDates, TimeProvider clock)
        {
            const int searchHorizonDays = 60;

            var result = new List<DateOnly>();
            var day = ClinicClock.Today(clock);

            for (var i = 0; i < searchHorizonDays && result.Count < ClinicFlowConstant.UpcomingDatesShown; i++)
            {
                if (IsWorkingDay(day) && !sessionDates.Contains(day))
                {
                    result.Add(day);
                }

                day = day.AddDays(1);
            }

            return result;
        }

        private static Error? ValidateWorkingDays(IReadOnlyCollection<DayOfWeek>? days, DayOfWeek weeklyHoliday)
        {
            if (days is null || days.Count == 0) return ClinicError.WorkingDaysRequired;
            if (days.Distinct().Count() != days.Count) return ClinicError.WorkingDaysInvalid;
            if (days.Contains(weeklyHoliday)) return ClinicError.WorkingDayIsHoliday;

            return null;
        }
    }
}
