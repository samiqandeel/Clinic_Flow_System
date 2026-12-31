namespace ClinicFlow.WebApi.Requests.Assistants;

// ‏الـ AssistantId بييجي من الـ URL، فالـ body فيه كلمة المرور بس.
public sealed record ResetAssistantPasswordRequest(string NewPassword);
