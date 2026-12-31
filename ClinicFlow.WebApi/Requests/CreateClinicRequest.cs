namespace ClinicFlow.WebApi.Requests.Clinics;

public sealed record CreateClinicRequest(
    string Name,
    string City,
    string Address,
    string? PhoneNumber,
    IReadOnlyCollection<DayOfWeek> WorkingDays);
