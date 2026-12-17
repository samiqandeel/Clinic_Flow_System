using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;

public sealed record BookAppointmentCommand(
    Guid ClinicId,
    DateOnly Date,
    string PatientName,
    string PhoneNumber,
    string? Notes

) : IRequest<Result<AppointmentDto>>;
