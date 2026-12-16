using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.ClinicSessions.Commands.CallNext;

// ‏MarkCurrentAsNoShow: true لو المريض الحالي اتنادى عليه ومردّش (بدل "اتكشف").
public sealed record CallNextCommand(Guid ClinicId, bool MarkCurrentAsNoShow = false)
    : IRequest<Result<CallNextDto>>;
