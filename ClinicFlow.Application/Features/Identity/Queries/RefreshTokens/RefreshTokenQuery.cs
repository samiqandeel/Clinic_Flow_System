using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Identity.Queries.RefreshTokens;

public record RefreshTokenQuery(string RefreshToken, string ExpiredAccessToken) : IRequest<Result<TokenResponse>>;