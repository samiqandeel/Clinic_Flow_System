using FluentValidation;

namespace ClinicFlow.Application.Features.Patiants.Commands.CreatePatiant;

public sealed class CreatePatiantCommandValidator : AbstractValidator<CreatePatiantCommand>
{
    public CreatePatiantCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);


        RuleFor(x => x.PhoneNumber)
         .NotEmpty().WithMessage("Phone number is required.")
         .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number must be 7–15 digits and may start with '+'.");

    }
}