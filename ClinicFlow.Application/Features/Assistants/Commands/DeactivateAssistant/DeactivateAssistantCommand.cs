using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Assistants.Commands.DeactivateAssistant;

public sealed record DeactivateAssistantCommand(Guid AssistantId)
    : IRequest<Result<Updated>>;
