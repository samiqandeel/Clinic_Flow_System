using FluentValidation;

namespace ClinicFlow.Application.Features.Assistants.Commands.ActivateAssistant;

public sealed class ActivateAssistantCommandValidator : AbstractValidator<ActivateAssistantCommand>
{
    public ActivateAssistantCommandValidator()
    {
        RuleFor(x => x.AssistantId)
            .NotEmpty().WithMessage("Assistant Id is required.");
    }
}
