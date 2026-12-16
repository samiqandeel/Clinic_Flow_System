using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.StartSession;

public sealed record StartSessionCommand(Guid ClinicId)
    : IRequest<Result<ClinicSessionDto>>;
