using FluentValidation;

namespace ClinicFlow.Application.Features.Assistants.Commands.DeactivateAssistant;

public sealed class DeactivateAssistantCommandValidator : AbstractValidator<DeactivateAssistantCommand>
{
    public DeactivateAssistantCommandValidator()
    {
        RuleFor(x => x.AssistantId)
            .NotEmpty().WithMessage("Assistant Id is required.");
    }
}
