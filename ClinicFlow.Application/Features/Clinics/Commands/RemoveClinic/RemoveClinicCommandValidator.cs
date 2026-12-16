using FluentValidation;

namespace ClinicFlow.Application.Features.Clinics.Commands.RemoveClinic;

public class RemoveClinicCommandValidator : AbstractValidator<RemoveClinicCommand>
{
    public RemoveClinicCommandValidator()
    {
        RuleFor(x => x.ClinicId)
            .NotEmpty().WithMessage("Clinic Id is required.");
    }
}
