namespace ClinicFlow.WebApi.Requests.Assistants;

public sealed record CreateAssistantRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    Guid ClinicId);
