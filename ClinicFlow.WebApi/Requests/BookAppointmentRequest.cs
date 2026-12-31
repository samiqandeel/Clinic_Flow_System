namespace ClinicFlow.WebApi.Requests.Appointments;

public sealed record BookAppointmentRequest(
    Guid ClinicId,
    DateOnly Date,
    string PatientName,
    string PhoneNumber,
    string? Notes);
