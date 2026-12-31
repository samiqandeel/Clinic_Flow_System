using Asp.Versioning;

using ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;
using ClinicFlow.Application.Features.Appointments.Commands.CancelAppointment;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.Application.Features.Appointments.Queries.GetAppointmentById;
using ClinicFlow.Application.Features.Appointments.Queries.GetBookableDates;
using ClinicFlow.Application.Features.Appointments.Queries.GetDayAppointments;
using ClinicFlow.WebApi.Requests.Appointments;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.WebApi.Controllers;

[Route("api/v{version:apiVersion}/appointments")]
[ApiVersion("1.0")]
public sealed class AppointmentsController(ISender sender) : ApiController
{
    // ‏المريض ملوش حساب، فالمواعيد المتاحة والحجز والمتابعة والإلغاء من غير login.
    [HttpGet("bookable-dates/{clinicId:guid}")]
    [ProducesResponseType(typeof(List<BookableDateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves the next bookable dates of a clinic.")]
    [EndpointDescription("Returns the next working days whose session has not started, with the expected queue number and time.")]
    [EndpointName("GetBookableDates")]
    public async Task<IActionResult> GetBookableDates(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new GetBookableDatesQuery(clinicId), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Books an appointment.")]
    [EndpointDescription("Finds or creates the patient by phone number and assigns the next queue number.")]
    [EndpointName("BookAppointment")]
    public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentRequest request, CancellationToken ct)
    {
        var command = new BookAppointmentCommand(
            request.ClinicId,
            request.Date,
            request.PatientName,
            request.PhoneNumber,
            request.Notes);

        var result = await sender.Send(command, ct);

        return result.Match(
            response => CreatedAtAction(
                nameof(GetAppointmentById),
                new { version = "1.0", appointmentId = response.AppointmentId },
                response),
            ToProblem);
    }

    [HttpGet("{appointmentId:guid}")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves an appointment by id.")]
    [EndpointDescription("Used by the patient to follow the booking.")]
    [EndpointName("GetAppointmentById")]
    public async Task<IActionResult> GetAppointmentById(Guid appointmentId, CancellationToken ct)
    {
        var result = await sender.Send(new GetAppointmentByIdQuery(appointmentId), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    // ‏PUT مش DELETE، لأن الحجز مبيتمسحش، حالته بس بتتغير.
    [HttpPut("{appointmentId:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Cancels an appointment.")]
    [EndpointDescription("Only a scheduled appointment can be cancelled.")]
    [EndpointName("CancelAppointment")]
    public async Task<IActionResult> CancelAppointment(Guid appointmentId, CancellationToken ct)
    {
        var result = await sender.Send(new CancelAppointmentCommand(appointmentId), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }

    [HttpGet("day/{clinicId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(DayAppointmentsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves the day list of a clinic.")]
    [EndpointDescription("Staff only. Without a date it returns the open session day, otherwise today.")]
    [EndpointName("GetDayAppointments")]
    public async Task<IActionResult> GetDayAppointments(Guid clinicId, [FromQuery] DateOnly? date, CancellationToken ct)
    {
        var result = await sender.Send(new GetDayAppointmentsQuery(clinicId, date), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }
}
