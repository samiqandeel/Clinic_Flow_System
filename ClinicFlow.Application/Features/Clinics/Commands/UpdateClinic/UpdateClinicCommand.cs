using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Clinics.Commands.UpdateClinic;

public sealed record UpdateClinicCommand(
    Guid ClinicId,
    string Name,
    string City,
    string Address,
    string? PhoneNumber,
    IReadOnlyCollection<DayOfWeek> WorkingDays

) : IRequest<Result<Updated>>;
