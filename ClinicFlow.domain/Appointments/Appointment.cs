using ClinicFlow.domain.Appointments.Events;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Patiants;

namespace ClinicFlow.domain.Appointments
{
    public sealed class Appointment : AuditableEntity
    {
        public Guid PatientId { get; private set; }
        public Guid ClinicId { get; private set; }
        public DateOnly Date { get; private set; }          
        public int Number { get; private set; }             
        public TimeOnly StartTime { get; private set; }    // Exected StartTime of the appointment, based on the clinic's schedule and the appointment number.
        public TimeOnly EndTime { get; private set; }
        public Status Status { get; private set; } = Status.Scheduled;
        public string? Notes { get; private set; }
        public bool ApproachingNotified { get; private set; }


        public Patient Patient { get; private set; } = null!;
        public Clinic Clinic { get; private set; } = null!;

        private Appointment() { }

        private Appointment(Guid id, Guid patientId, Guid clinicId, DateOnly date, AppointmentSlot slot, string? notes)
            : base(id)
        {
            PatientId = patientId;
            ClinicId = clinicId;
            Date = date;
            Number = slot.Number;
            StartTime = slot.StartTime;
            EndTime = slot.EndTime;
            Notes = notes;
        }

        // internal: الحجز لازم يعدّي من Clinic.BookAppointment عشان قواعد العيادة تتطبق.
        internal static Result<Appointment> Create(
            Guid id, Guid patientId, Guid clinicId, DateOnly date, int number, ClinicRules rules , string? notes, TimeProvider clock)
        {
            if (id == Guid.Empty) return AppointmentErrors.IdRequired;
            if (patientId == Guid.Empty) return AppointmentErrors.PatientIdRequired;
            if (clinicId == Guid.Empty) return AppointmentErrors.ClinicIdRequired;
            if (date < ClinicClock.Today(clock)) return AppointmentErrors.DateInPast;

            var slotResult = AppointmentSlot.FromNumber(number , rules);
            if (slotResult.IsError) return slotResult.TopError;

            var appointment = new Appointment(id, patientId, clinicId, date, slotResult.Value, notes);

            // ‏بنبلّغ الشاشات المفتوحة إن فيه حجز جديد.
            appointment.AddDomainEvent(new AppointmentCollectionModified());

            return appointment;
        }

        public void UpdateNotes(string? notes) => Notes = notes;

        public bool IsActive => Status == Status.Scheduled || Status == Status.InProgress;

        internal Result<Updated> Start()
        {
            if (Status != Status.Scheduled) return AppointmentErrors.NotScheduled;

            Status = Status.InProgress;
            return Result.Updated;
        }

        public Result<Updated> Complete()
        {
            if (Status != Status.InProgress) return AppointmentErrors.NotInProgress;

            Status = Status.Completed;
            return Result.Updated;
        }

        public Result<Updated> Cancel()
        {
            if (Status != Status.Scheduled) return AppointmentErrors.NotScheduled;

            Status = Status.Cancelled;

            AddDomainEvent(new AppointmentCollectionModified());

            return Result.Updated;
        }

        public Result<Updated> MarkNoShow()
        {
            if (!IsActive) return AppointmentErrors.NotActive;

            Status = Status.NoShow;
            return Result.Updated;
        }



        internal void MarkApproaching(int patientsAhead)
        {
            if (ApproachingNotified) return;

            ApproachingNotified = true;
            AddDomainEvent(new AppointmentApproaching(Id, patientsAhead));
        }


    }
}
