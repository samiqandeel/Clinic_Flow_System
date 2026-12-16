using FluentValidation;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CloseSession;

public sealed class CloseSessionCommandValidator : AbstractValidator<CloseSessionCommand>
{
    public CloseSessionCommandValidator()
    {
        RuleFor(x => x.ClinicId)
            .NotEmpty().WithMessage("Clinic Id is required.");
    }
}
