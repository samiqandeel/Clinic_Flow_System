using FluentValidation;


namespace ClinicFlow.Application.Features.Patiants.Commands.UpdatePatiant;

public sealed class UpdatePatiantommandValidator : AbstractValidator<UpdatePatiantCommand>
{
    public UpdatePatiantommandValidator()
    {
        RuleFor(x => x.PatiantId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);


        RuleFor(x => x.PhoneNumber)
          .NotEmpty().WithMessage("Phone number is required.")
          .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number must be 7–15 digits and may start with '+'.");
}
}