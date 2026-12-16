using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;

public sealed record CreateClinicCommand(
    string Name,
    string City,
    string Address,
    string? PhoneNumber,
    IReadOnlyCollection<DayOfWeek> WorkingDays

) : IRequest<Result<ClinicDto>>;
