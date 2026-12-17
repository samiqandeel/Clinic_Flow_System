using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Common.Errors
{

    public static class ApplicationErrors
    {
        public static Error Unexpected =>
            Error.UnExpected("General.Unexpected", "An unexpected error occurred.");

        public static Error ConcurrencyConflict =>
            Error.Conflict("General.ConcurrencyConflict", "The record was modified by another request. Please retry.");

        public static Error InvalidRequest =>
            Error.Validation("General.InvalidRequest", "The request is invalid.");

        public static Error ClinicNotFound =>
            Error.Notfound("Clinic.NotFound", "Clinic was not found.");

        public static Error ClinicAlreadyExists =>
            Error.Conflict("Clinic.AlreadyExists", "A clinic with the same name already exists in this city.");

        public static Error ClinicHasScheduledAppointments =>
            Error.Conflict("Clinic.HasScheduledAppointments", "The clinic has scheduled appointments and cannot be changed or deleted.");

        public static Error CannotDeleteClinicWithHistory =>
            Error.Conflict("Clinic.CannotDeleteWithHistory", "The clinic has appointments or sessions history and cannot be deleted.");

        public static Error ClinicHasAssignedEmployees =>
            Error.Conflict("Clinic.HasAssignedEmployees", "The clinic is assigned to one or more employees and cannot be deleted.");

        public static Error ClinicAlreadyHasAssistant =>
            Error.Conflict("Clinic.AlreadyHasAssistant", "The clinic already has an active assistant.");

        public static Error ClinicSessionNotFound =>
            Error.Notfound("ClinicSession.NotFound", "There is no open session for this clinic.");

        public static Error PatientNotFound =>
            Error.Notfound("Patient.NotFound", "Patient was not found.");

        public static Error PatientPhoneNumberAlreadyExists =>
            Error.Conflict("Patient.PhoneNumber.AlreadyExists", "A patient with this phone number already exists.");

        public static Error PatientHasScheduledAppointments =>
            Error.Conflict("Patient.HasScheduledAppointments", "The patient has scheduled appointments and cannot be deleted.");

        public static Error AppointmentNotFound =>
            Error.Notfound("Appointment.NotFound", "Appointment was not found.");

        public static Error AppointmentPatientAlreadyBooked =>
            Error.Conflict("Appointment.Patient.AlreadyBooked", "The patient already has a scheduled appointment in this clinic on this day.");

        public static Error AppointmentNumberAlreadyTaken =>
            Error.Conflict("Appointment.Number.AlreadyTaken", "This appointment number was just taken. Please try again.");

        public static Error EmployeeNotFound =>
            Error.Notfound("Employee.NotFound", "Employee was not found.");

        public static Error EmployeeAlreadyExists =>
            Error.Conflict("Employee.AlreadyExists", "An employee with the same identity already exists.");

        public static Error AuthInvalidCredentials =>
            Error.Autherization("Auth.InvalidCredentials", "Invalid username or password.");

        public static Error AuthUserNotFound =>
            Error.Notfound("Auth.UserNotFound", "User was not found.");

        public static Error AuthUserAlreadyExists =>
            Error.Conflict("Auth.UserAlreadyExists", "A user with this username already exists.");

        public static Error AuthUnauthorized =>
            Error.Autherization("Auth.Unauthorized", "You are not authenticated.");

        public static Error AuthAccessDenied =>
            Error.Forbidden("Auth.AccessDenied", "You do not have permission to perform this action.");

        public static Error RefreshTokenNotFound =>
            Error.Autherization("RefreshToken.NotFound", "Refresh token is invalid.");

        public static Error RefreshTokenExpired =>
            Error.Autherization("RefreshToken.Expired", "Refresh token has expired. Please log in again.");

        public static Error RefreshTokenRevoked =>
            Error.Autherization("RefreshToken.Revoked", "Refresh token has been revoked.");

        public static Error CannotDeletePatientWithAppointments =>
            Error.Conflict("Patient.CannotDeleteWithAppointments", "The patient has scheduled appointments and cannot be deleted.");
    }
}