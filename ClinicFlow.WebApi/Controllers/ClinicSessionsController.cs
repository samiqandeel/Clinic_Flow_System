using Asp.Versioning;

using ClinicFlow.Application.Features.ClinicSessions.Commands.CallNext;
using ClinicFlow.Application.Features.ClinicSessions.Commands.CloseSession;
using ClinicFlow.Application.Features.ClinicSessions.Commands.StartSession;
using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.Application.Features.ClinicSessions.Queries.GetCurrentSession;
using ClinicFlow.domain.Identity;
using ClinicFlow.WebApi.Requests.ClinicSessions;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.WebApi.Controllers;

[Route("api/v{version:apiVersion}/clinics/{clinicId:guid}/sessions")]
[ApiVersion("1.0")]
public sealed class ClinicSessionsController(ISender sender) : ApiController
{
    // ‏المريض بيتابع منها الدور الحالي من غير login.
    [HttpGet("current")]
    [ProducesResponseType(typeof(ClinicSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves the open session of a clinic.")]
    [EndpointDescription("Returns 404 when no session is open.")]
    [EndpointName("GetCurrentSession")]
    public async Task<IActionResult> GetCurrentSession(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new GetCurrentSessionQuery(clinicId), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    // ‏التحكم في الطابور للمساعد بس، والدكتور عرض فقط.
    [HttpPost("start")]
    [Authorize(Roles = nameof(Role.Assistant))]
    [ProducesResponseType(typeof(ClinicSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Starts today's session.")]
    [EndpointDescription("Assistant only. Closes booking for today and force-closes a forgotten older session.")]
    [EndpointName("StartSession")]
    public async Task<IActionResult> StartSession(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new StartSessionCommand(clinicId), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpPost("call-next")]
    [Authorize(Roles = nameof(Role.Assistant))]
    [ProducesResponseType(typeof(CallNextDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Calls the next patient.")]
    [EndpointDescription("Assistant only. Finishes the current patient as completed or no-show, then calls the next one.")]
    [EndpointName("CallNext")]
    public async Task<IActionResult> CallNext(Guid clinicId, [FromBody] CallNextRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new CallNextCommand(clinicId, request.MarkCurrentAsNoShow), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpPost("close")]
    [Authorize(Roles = nameof(Role.Assistant))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Closes the open session.")]
    [EndpointDescription("Assistant only. Waiting patients become no-show. Fails while a patient is in progress.")]
    [EndpointName("CloseSession")]
    public async Task<IActionResult> CloseSession(Guid clinicId, CancellationToken ct)
    {
        var result = await sender.Send(new CloseSessionCommand(clinicId), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }
}
