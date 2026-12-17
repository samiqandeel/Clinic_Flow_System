using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.Application.Features.Appointments.Mappers;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetAppointmentById;

public class GetAppointmentByIdQueryHandler(
    ILogger<GetAppointmentByIdQueryHandler> logger,
    IAppDbcontext context
    )
    : IRequestHandler<GetAppointmentByIdQuery, Result<AppointmentDto>>
{
    private readonly ILogger<GetAppointmentByIdQueryHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;

    public async Task<Result<AppointmentDto>> Handle(GetAppointmentByIdQuery query, CancellationToken ct)
    {
        var appointment = await _context.Appointments.AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Clinic)
            .FirstOrDefaultAsync(a => a.Id == query.AppointmentId, ct);

        if (appointment is null)
        {
            _logger.LogWarning("Appointment with id {AppointmentId} was not found", query.AppointmentId);

            return ApplicationErrors.AppointmentNotFound;
        }

        return appointment.ToDto(
            appointment.Clinic.Name!,
            appointment.Patient.Name!,
            appointment.Patient.PhoneNumber!);
    }
}
