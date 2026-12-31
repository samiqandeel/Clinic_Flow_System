using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Patiants.Commands.UpdatePatiant;

public sealed record UpdatePatiantCommand(
    Guid PatiantId,
    string Name,
    string PhoneNumber

) : IRequest<Result<Updated>> , ISensitiveRequest;