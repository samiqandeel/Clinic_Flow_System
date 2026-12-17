namespace ClinicFlow.Application.Features.Appointments.Dtos;

public class BookableDateDto
{
    public DateOnly Date { get; set; }

    public int ExpectedNumber { get; set; }

    public TimeOnly? ExpectedTime { get; set; }

    public int AvailableSlots { get; set; }
    public bool IsFull { get; set; }
}
