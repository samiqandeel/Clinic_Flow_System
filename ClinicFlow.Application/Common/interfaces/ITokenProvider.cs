using System.Security.Claims;

using ClinicFlow.Application.Features.Identity;
using ClinicFlow.Application.Features.Identity.Dtos;
using ClinicFlow.domain.Common.Results;

namespace ClinicFlow.Application.Common.Interfaces;

public interface ITokenProvider
{
    Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default);

    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}