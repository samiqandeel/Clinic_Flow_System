using FluentValidation;

namespace ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;

public sealed class CreateClinicCommandValidator : AbstractValidator<CreateClinicCommand>
{
    public CreateClinicCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100);

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(200);

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number must be 7–15 digits and may start with '+'.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.WorkingDays)
            .NotEmpty().WithMessage("At least one working day is required.");

        RuleForEach(x => x.WorkingDays)
            .IsInEnum().WithMessage("Working day value is invalid.");
    }
}
