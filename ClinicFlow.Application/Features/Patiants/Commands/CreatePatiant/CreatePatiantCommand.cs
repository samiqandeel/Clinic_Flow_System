using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Patiants.Commands.CreatePatiant;

public sealed record CreatePatiantCommand(
    string Name,
    string PhoneNumber

) : IRequest<Result<PatiantDto>> , ISensitiveRequest;