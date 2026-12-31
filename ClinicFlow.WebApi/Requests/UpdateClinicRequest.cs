namespace ClinicFlow.WebApi.Requests.Clinics;

// ‏جسم طلب التعديل من غير ClinicId، لأن الـ Id بييجي من الـ URL.
public sealed record UpdateClinicRequest(
    string Name,
    string City,
    string Address,
    string? PhoneNumber,
    IReadOnlyCollection<DayOfWeek> WorkingDays);
