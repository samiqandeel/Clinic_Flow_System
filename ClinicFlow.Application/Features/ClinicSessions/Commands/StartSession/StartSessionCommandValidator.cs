using FluentValidation;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.StartSession;

public sealed class StartSessionCommandValidator : AbstractValidator<StartSessionCommand>
{
    public StartSessionCommandValidator()
    {
        RuleFor(x => x.ClinicId)
            .NotEmpty().WithMessage("Clinic Id is required.");
    }
}
