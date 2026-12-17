using FluentValidation;

namespace ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;

public sealed class BookAppointmentCommandValidator : AbstractValidator<BookAppointmentCommand>
{
    public BookAppointmentCommandValidator()
    {
        RuleFor(x => x.ClinicId)
            .NotEmpty().WithMessage("Clinic Id is required.");

        RuleFor(x => x.Date)
            .NotEqual(default(DateOnly)).WithMessage("Date is required.");

        RuleFor(x => x.PatientName)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number must be 7–15 digits and may start with '+'.");

        RuleFor(x => x.Notes)
            .MaximumLength(500);
    }
}
