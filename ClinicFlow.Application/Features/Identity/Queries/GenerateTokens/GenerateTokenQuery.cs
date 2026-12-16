using ClinicFlow.domain.Common.Results;
using MediatR;

namespace ClinicFlow.Application.Features.Identity.Queries.GenerateTokens;

public record GenerateTokenQuery(
    string Email,
    string Password) : IRequest<Result<TokenResponse>>;