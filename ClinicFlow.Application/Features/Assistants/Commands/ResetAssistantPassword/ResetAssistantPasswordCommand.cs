using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Assistants.Commands.ResetAssistantPassword;

public sealed record ResetAssistantPasswordCommand(Guid AssistantId, string NewPassword)
    : IRequest<Result<Updated>>, ISensitiveRequest;
