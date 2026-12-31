using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Appointments.Events;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Constants;
using ClinicFlow.domain.Common.Results;
using static System.Collections.Specialized.BitVector32;

namespace ClinicFlow.domain.Clinics
{


    public sealed record CallNextResult(Appointment? Called);

    public sealed class ClinicSession : AuditableEntity
    {
        public Guid ClinicId { get; private set; }
        public DateOnly Date { get; private set; }
        public int CurrentNumber { get; private set; }                  
        public SessionState State { get; private set; } = SessionState.Open;

        private ClinicSession() { }

        private ClinicSession(Guid id, Guid clinicId, DateOnly date) : base(id)
        {
            ClinicId = clinicId;
            Date = date;
        }

    
        public static Result<ClinicSession> Start(
            Guid id, Clinic clinic, DateOnly date, TimeProvider clock,
            IReadOnlyCollection<ClinicSession> existingSessions)
        {
            if (id == Guid.Empty) return ClinicSessionErrors.IdRequired;
            if (!clinic.IsWorkingDay(date)) return AppointmentErrors.ClinicNotWorkingDay;
            if (date != ClinicClock.Today(clock)) return ClinicSessionErrors.NotToday;

            var ofThisClinic = existingSessions.Where(s => s.ClinicId == clinic.Id).ToList();
            if (ofThisClinic.Any(s => s.Date == date)) return ClinicSessionErrors.AlreadyStartedForDate;
            if (ofThisClinic.Any(s => s.State == SessionState.Open)) return ClinicSessionErrors.PreviousSessionStillOpen;

            var session = new ClinicSession(id, clinic.Id, date);
            session.AddDomainEvent(new AppointmentCollectionModified());
            return session;
        }

        public Result<CallNextResult> CallNext(
            IReadOnlyCollection<Appointment> dayAppointments,
            ClinicRules rules,
            CurrentOutcome outcome = CurrentOutcome.Completed)
        {
            if (State == SessionState.Closed) return ClinicSessionErrors.AlreadyClosed;

            var day = DayOf(dayAppointments);

            var current = day.FirstOrDefault(a => a.Status == Status.InProgress);
            if (current is not null)
            {
                var finished = outcome == CurrentOutcome.NoShow ? current.MarkNoShow() : current.Complete();
                if (finished.IsError) return finished.TopError;
            }

            AddDomainEvent(new AppointmentCollectionModified());

            var next = day.FirstOrDefault(a => a.Status == Status.Scheduled);
            if (next is null) return new CallNextResult(null);  

            var started = next.Start();
            if (started.IsError) return started.TopError;

            CurrentNumber = next.Number;
            // notify patient is Before 5 patients ahead of them, and only if they haven't been notified yet (Domain Event).
            NotifyApproaching(day , rules.NotifyWhenPatientsAhead);
            return new CallNextResult(next);
        }

        public Result<Updated> Close(IReadOnlyCollection<Appointment> dayAppointments) =>
            CloseCore(dayAppointments, completeInProgress: false);

        public Result<Updated> ForceClose(IReadOnlyCollection<Appointment> dayAppointments) =>
            CloseCore(dayAppointments, completeInProgress: true);

        private Result<Updated> CloseCore(IReadOnlyCollection<Appointment> dayAppointments, bool completeInProgress)
        {
            if (State == SessionState.Closed) return ClinicSessionErrors.AlreadyClosed;

            var day = DayOf(dayAppointments);

            var current = day.FirstOrDefault(a => a.Status == Status.InProgress);
            if (current is not null)
            {
                if (!completeInProgress) return ClinicSessionErrors.PatientInProgress;

                var done = current.Complete();
                if (done.IsError) return done.TopError;
            }
            foreach (var waiting in day.Where(a => a.Status == Status.Scheduled))
            {
                waiting.MarkNoShow();
            }

            State = SessionState.Closed;
           AddDomainEvent(new AppointmentCollectionModified());

            return Result.Updated;
        }

        private List<Appointment> DayOf(IReadOnlyCollection<Appointment> all) =>
            all.Where(a => a.ClinicId == ClinicId && a.Date == Date)
               .OrderBy(a => a.Number)
               .ToList();

        private static void NotifyApproaching(List<Appointment> day , int notifyWhenAhead)
        {
            var waiting = day.Where(a => a.Status == Status.Scheduled).ToList();   // مرتبين بالرقم

            for (var i = 0; i < waiting.Count; i++)
            {
                var ahead = i + 1;   // +1 = اللي جوّه الكشف دلوقتي
                if (ahead > notifyWhenAhead) break;

                waiting[i].MarkApproaching(ahead);
            }
        }
    }
}
