using Asp.Versioning;

using ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;
using ClinicFlow.Application.Features.Clinics.Commands.RemoveClinic;
using ClinicFlow.Application.Features.Clinics.Commands.UpdateClinic;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.Application.Features.Clinics.Queries.GetClinicById;
using ClinicFlow.Application.Features.Clinics.Queries.GetClinics;
using ClinicFlow.Application.Features.Clinics.Queries.GetMyClinics;
using ClinicFlow.domain.Identity;
using ClinicFlow.WebApi.Requests.Clinics;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.WebApi.Controllers;

[Route("api/v{version:apiVersion}/clinics")]
[ApiVersion("1.0")]
public sealed class ClinicsController(ISender sender) : ApiController
{
    // ‏المريض من غير حساب محتاج يشوف العيادات، فالقراءة متاحة للكل.
    [HttpGet]
    [ProducesResponseType(typeof(List<ClinicDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves all clinics.")]
    [EndpointDescription("Returns every clinic with its address and working days.")]
    [EndpointName("GetClinics")]
    public async Task<IActionResult> GetClinics(CancellationToken ct)
    {
        var result = await sender.Send(new GetClinicsQuery(), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpGet("{clinicId:guid}")]
    [ProducesResponseType(typeof(ClinicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves a clinic by id.")]
    [EndpointDescription("Returns the clinic details if it exists.")]
    [EndpointName("GetClinicById")]
    public async Task<IActionResult> GetClinicById(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new GetClinicByIdQuery(clinicId), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpGet("mine")]
    [Authorize]
    [EndpointSummary("Retrieves the current staff member's clinics.")]
    [EndpointDescription("returns the clinics associated with the currently authenticated staff member.")]
    [EndpointName("GetMyClinics")]
    [ProducesResponseType(typeof(List<ClinicDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyClinics(CancellationToken ct)
    {
        var result = await sender.Send(new GetMyClinicsQuery(), ct);

        return result.Match(response => Ok(response), ToProblem);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Doctor))]
    [ProducesResponseType(typeof(ClinicDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Creates a new clinic.")]
    [EndpointDescription("Doctor only. The clinic name must be unique within its city and Friday cannot be a working day.")]
    [EndpointName("CreateClinic")]
    public async Task<IActionResult> CreateClinic([FromBody] CreateClinicRequest request, CancellationToken ct)
    {
        var command = new CreateClinicCommand(
            request.Name,
            request.City,
            request.Address,
            request.PhoneNumber,
            request.WorkingDays);

        var result = await sender.Send(command, ct);

        // ‏201 ومعاه عنوان العيادة الجديدة في Location header.
        return result.Match(
            response => CreatedAtAction(
                nameof(GetClinicById),
                new { version = "1.0", clinicId = response.ClinicId },
                response),
            ToProblem);
    }

    [HttpPut("{clinicId:guid}")]
    [Authorize(Roles = nameof(Role.Doctor))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Updates a clinic.")]
    [EndpointDescription("Doctor only. Working days cannot change while there are upcoming scheduled appointments.")]
    [EndpointName("UpdateClinic")]
    public async Task<IActionResult> UpdateClinic(Guid clinicId, [FromBody] UpdateClinicRequest request, CancellationToken ct)
    {
        var command = new UpdateClinicCommand(
            clinicId,
            request.Name,
            request.City,
            request.Address,
            request.PhoneNumber,
            request.WorkingDays);

        var result = await sender.Send(command, ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }

    [HttpDelete("{clinicId:guid}")]
    [Authorize(Roles = nameof(Role.Doctor))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Deletes a clinic.")]
    [EndpointDescription("Doctor only. A clinic with appointments, sessions or assigned employees cannot be deleted.")]
    [EndpointName("RemoveClinic")]
    public async Task<IActionResult> RemoveClinic(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new RemoveClinicCommand(clinicId), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }
}
