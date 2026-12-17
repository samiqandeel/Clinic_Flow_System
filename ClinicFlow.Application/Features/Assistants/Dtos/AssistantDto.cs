namespace ClinicFlow.Application.Features.Assistants.Dtos;

public class AssistantDto
{
    public Guid AssistantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<Guid> ClinicIds { get; set; } = [];
    public List<string> ClinicNames { get; set; } = [];
}
