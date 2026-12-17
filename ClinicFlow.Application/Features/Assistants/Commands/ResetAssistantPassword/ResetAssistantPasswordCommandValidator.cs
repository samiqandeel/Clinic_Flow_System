using FluentValidation;

namespace ClinicFlow.Application.Features.Assistants.Commands.ResetAssistantPassword;

public sealed class ResetAssistantPasswordCommandValidator : AbstractValidator<ResetAssistantPasswordCommand>
{
    public ResetAssistantPasswordCommandValidator()
    {
        RuleFor(x => x.AssistantId)
            .NotEmpty().WithMessage("Assistant Id is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.");
    }
}
