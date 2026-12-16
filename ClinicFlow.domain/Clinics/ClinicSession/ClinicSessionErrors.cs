using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.domain.Clinics
{
    public static class ClinicSessionErrors
    {
        public static readonly Error IdRequired =
            Error.Validation("ClinicSession.Id.Required", "ClinicSession Id is required.");

        // ‏مينفعش نبدأ جلسة ليوم غير النهارده.
        public static Error NotToday =>
            Error.Validation("ClinicSession.NotToday", "A session can only be started for today.");

        // ---- جديد (الخطوة 3) ----
        public static Error AlreadyStartedForDate =>
            Error.Conflict("ClinicSession.AlreadyStarted", "A session was already started for this clinic on this date.");

        public static Error PreviousSessionStillOpen =>
            Error.Conflict("ClinicSession.PreviousStillOpen", "Another session of this clinic is still open.");

        public static Error AlreadyClosed =>
            Error.Conflict("ClinicSession.AlreadyClosed", "The session is already closed.");

        public static Error PatientInProgress =>
            Error.Conflict("ClinicSession.PatientInProgress", "Finish the current patient before closing the day.");
    }
}
