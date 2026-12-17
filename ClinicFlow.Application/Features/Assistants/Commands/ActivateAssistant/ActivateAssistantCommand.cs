using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Assistants.Commands.ActivateAssistant;

public sealed record ActivateAssistantCommand(Guid AssistantId)
    : IRequest<Result<Updated>>;
