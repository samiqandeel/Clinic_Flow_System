using Asp.Versioning;

using ClinicFlow.Application.Features.Assistants.Commands.ActivateAssistant;
using ClinicFlow.Application.Features.Assistants.Commands.CreateAssistant;
using ClinicFlow.Application.Features.Assistants.Commands.DeactivateAssistant;
using ClinicFlow.Application.Features.Assistants.Commands.ResetAssistantPassword;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.Application.Features.Assistants.Queries.GetAssistants;
using ClinicFlow.domain.Identity;
using ClinicFlow.WebApi.Requests.Assistants;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.WebApi.Controllers;

// ‏إدارة الفريق كلها للدكتور، فالـ Authorize على الـ controller كله.
[Route("api/v{version:apiVersion}/assistants")]
[ApiVersion("1.0")]
[Authorize(Roles = nameof(Role.Doctor))]
public sealed class AssistantsController(ISender sender) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<AssistantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves all assistants.")]
    [EndpointDescription("Doctor only. Includes active and deactivated assistants.")]
    [EndpointName("GetAssistants")]
    public async Task<IActionResult> GetAssistants(CancellationToken ct)
    {
        var result = await sender.Send(new GetAssistantQuery(), ct);

        return result.Match(
            response => Ok(response),
            ToProblem);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AssistantDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Creates a new assistant.")]
    [EndpointDescription("Doctor only. Each clinic has exactly one active assistant.")]
    [EndpointName("CreateAssistant")]
    public async Task<IActionResult> CreateAssistant([FromBody] CreateAssistantRequest request, CancellationToken ct)
    {
        var command = new CreateAssistantCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.ClinicId);

        var result = await sender.Send(command, ct);

        return result.Match(
            response => CreatedAtAction(nameof(GetAssistants), new { version = "1.0" }, response),
            ToProblem);
    }

    [HttpPut("{assistantId:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Activates an assistant.")]
    [EndpointDescription("Doctor only. Fails if the clinic already has another active assistant.")]
    [EndpointName("ActivateAssistant")]
    public async Task<IActionResult> ActivateAssistant(Guid assistantId, CancellationToken ct)
    {
        var result = await sender.Send(new ActivateAssistantCommand(assistantId), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }

    [HttpPut("{assistantId:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Deactivates an assistant.")]
    [EndpointDescription("Doctor only. Blocks login and removes the refresh tokens.")]
    [EndpointName("DeactivateAssistant")]
    public async Task<IActionResult> DeactivateAssistant(Guid assistantId, CancellationToken ct)
    {
        var result = await sender.Send(new DeactivateAssistantCommand(assistantId), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }

    [HttpPut("{assistantId:guid}/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Resets an assistant's password.")]
    [EndpointDescription("Doctor only. The assistant has to log in again.")]
    [EndpointName("ResetAssistantPassword")]
    public async Task<IActionResult> ResetAssistantPassword(Guid assistantId, [FromBody] ResetAssistantPasswordRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new ResetAssistantPasswordCommand(assistantId, request.NewPassword), ct);

        return result.Match(
            _ => NoContent(),
            ToProblem);
    }
}
