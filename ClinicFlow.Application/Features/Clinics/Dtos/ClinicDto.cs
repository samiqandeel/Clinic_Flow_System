namespace ClinicFlow.Application.Features.Clinics.Dtos;

public class ClinicDto
{
    public Guid ClinicId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public List<DayOfWeek> WorkingDays { get; set; } = [];
}
