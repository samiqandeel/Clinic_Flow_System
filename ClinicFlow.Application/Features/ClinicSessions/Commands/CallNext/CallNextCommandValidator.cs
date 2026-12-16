using FluentValidation;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CallNext;

public sealed class CallNextCommandValidator : AbstractValidator<CallNextCommand>
{
    public CallNextCommandValidator()
    {
        RuleFor(x => x.ClinicId)
            .NotEmpty().WithMessage("Clinic Id is required.");
    }
}
