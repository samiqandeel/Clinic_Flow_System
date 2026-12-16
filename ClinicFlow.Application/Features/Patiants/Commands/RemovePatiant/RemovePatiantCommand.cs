using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Patiants.Commands.RemovePatiant;

public sealed record RemovePatiantCommand(Guid PatiantId)
    : IRequest<Result<Deleted>>;