using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CloseSession;

public sealed record CloseSessionCommand(Guid ClinicId)
    : IRequest<Result<Updated>>;
