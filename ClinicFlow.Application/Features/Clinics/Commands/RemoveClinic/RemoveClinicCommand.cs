using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Clinics.Commands.RemoveClinic;

public sealed record RemoveClinicCommand(Guid ClinicId)
    : IRequest<Result<Deleted>>;
