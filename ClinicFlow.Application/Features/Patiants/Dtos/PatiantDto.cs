namespace ClinicFlow.Application.Features.Patiants.Dtos;

public class PatiantDto
{
    public Guid PatiantsId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}