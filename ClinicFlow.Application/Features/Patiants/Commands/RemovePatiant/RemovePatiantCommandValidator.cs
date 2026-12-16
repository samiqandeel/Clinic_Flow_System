using ClinicFlow.Application.Features.Patiants.Commands.RemovePatiant;
using FluentValidation;

namespace ClinicFlow.Application.Features.Patiants.Commands.RemovePatiant;

public class RemovePatiantCommandValidator : AbstractValidator<RemovePatiantCommand>
{
    public RemovePatiantCommandValidator()
    {
        RuleFor(x => x.PatiantId)
            .NotEmpty().WithMessage("Patiant Id is required.");
    }
}