using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Appointments.Commands.CancelAppointment;

public sealed record CancelAppointmentCommand(Guid AppointmentId)
    : IRequest<Result<Updated>>;
