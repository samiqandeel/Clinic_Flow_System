using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.domain.Employee
{
    public static class EmployeeErrors
    {
        public static readonly Error IdRequired =
            Error.Validation("Employee.Id.Required", "Employee Id is required.");

        public static Error FirstNameRequired =>
            Error.Validation("Employee.FirstName.Required", "First name is required.");

        public static Error LastNameRequired =>
            Error.Validation("Employee.LastName.Required", "Last name is required.");

        public static Error RoleInvalid =>
            Error.Validation("Employee.Role.Invalid", "Invalid role assigned to employee.");

        public static Error ClinicIdInvalid =>
            Error.Validation("Employee.Clinic.Invalid", "Clinic Id cannot be empty.");

        public static Error ClinicRequiredForAssistant =>
            Error.Validation("Employee.Clinic.Required", "An assistant must be assigned to at least one clinic.");

        public static Error DoctorIsNotAssignable =>
            Error.Validation("Employee.Doctor.NotAssignable", "The doctor has access to all clinics; do not assign clinics to him.");

        public static Error DoctorCannotBeDeactivated =>
            Error.Conflict("Employee.Doctor.CannotDeactivate", "The doctor account cannot be deactivated.");

        public static Error Inactive =>
            Error.Autherization("Employee.Inactive", "This account is deactivated.");

        public static Error ClinicAccessDenied =>
            Error.Forbidden("Employee.Clinic.AccessDenied", "You do not have access to this clinic.");
    }
}