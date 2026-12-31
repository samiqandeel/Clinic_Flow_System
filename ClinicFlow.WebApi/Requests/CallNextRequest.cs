namespace ClinicFlow.WebApi.Requests.ClinicSessions;

// ‏true لو المريض الحالي اتنادى عليه ومردّش.
public sealed record CallNextRequest(bool MarkCurrentAsNoShow = false);
