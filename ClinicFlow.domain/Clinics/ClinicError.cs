using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.domain.Clinics
{
    public static class ClinicError
    {
        public static readonly Error IdRequired =
            Error.Validation("Clinic.Id.Required", "Clinic Id is required.");

        public static Error NameRequired =>
            Error.Validation("Clinic.Name.Required", "Name is required.");

        public static Error CityRequired =>
            Error.Validation("Clinic.City.Required", "City is required.");

        public static Error AddressRequired =>
            Error.Validation("Clinic.Address.Required", "Address is required.");

        public static Error PhoneNumRequired =>
            Error.Validation("Clinic.PhoneNum.Required", "Phone number is required.");

        public static Error WorkingDaysRequired =>
            Error.Validation("Clinic.WorkingDays.Required", "At least one working day is required.");

        public static Error WorkingDaysInvalid =>
     Error.Validation("Clinic.WorkingDays.Invalid", "Working days value is invalid.");
        public static Error WorkingDayIsHoliday =>
            Error.Validation("Clinic.WorkingDays.Holiday", "Friday is a weekly holiday and cannot be a working day.");
    }
}
