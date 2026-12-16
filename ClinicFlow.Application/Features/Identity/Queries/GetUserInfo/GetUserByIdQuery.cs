using ClinicFlow.Application.Features.Identity.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Identity.Queries.GetUserInfo;

public sealed record GetUserByIdQuery(string? UserId) : IRequest<Result<AppUserDto>>;