using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.domain.Appointments
{
    public static class AppointmentErrors
    {
        public static readonly Error IdRequired =
            Error.Validation("Appointment.Id.Required", "Appointment Id is required.");

        public static Error PatientIdRequired =>
            Error.Validation("Appointment.PatientId.Required", "PatientId is required.");

        public static Error ClinicIdRequired =>
            Error.Validation("Appointment.ClinicId.Required", "ClinicId is required.");

        public static Error DateInPast =>
            Error.Validation("Appointment.Date.InPast", "Appointment date cannot be in the past.");

        public static Error NumberInvalid =>
            Error.Validation("Appointment.Number.Invalid", "Appointment number must be 1 or more.");

        public static Error DayIsFull =>
            Error.Conflict("Appointment.Day.Full", "No more appointments available on this day.");

        public static Error ClinicNotWorkingDay =>
            Error.Validation("Appointment.Clinic.NotWorkingDay", "The clinic does not work on this day.");

        public static Error NotScheduled =>
            Error.Conflict("Appointment.Status.NotScheduled", "Only a scheduled appointment can change status.");
        public static Error NotInProgress =>
             Error.Conflict("Appointment.Status.NotInProgress", "Only an in-progress appointment can be completed.");

        public static Error NotActive =>
            Error.Conflict("Appointment.Status.NotActive", "The appointment is already finished or cancelled.");
        
        
        public static Error SessionStarted =>
            Error.Conflict("Appointment.Day.SessionStarted", "Booking for this day is closed because the clinic session has started.");
    }
}
