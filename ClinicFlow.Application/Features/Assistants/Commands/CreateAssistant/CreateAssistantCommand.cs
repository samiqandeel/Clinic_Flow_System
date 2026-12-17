using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Assistants.Commands.CreateAssistant;

public sealed record CreateAssistantCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    Guid ClinicId

) : IRequest<Result<AssistantDto>>, ISensitiveRequest;
