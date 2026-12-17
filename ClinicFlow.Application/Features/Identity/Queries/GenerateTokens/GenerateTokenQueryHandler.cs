using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Identity.Queries.GenerateTokens;

public class GenerateTokenQueryHandler(ILogger<GenerateTokenQueryHandler> logger, IIdentityService identityService, ITokenProvider tokenProvider, IAppDbcontext context)
    : IRequestHandler<GenerateTokenQuery, Result<TokenResponse>>
{
    private readonly ILogger<GenerateTokenQueryHandler> _logger = logger;
    private readonly IIdentityService _identityService = identityService;
    private readonly ITokenProvider _tokenProvider = tokenProvider;
    private readonly IAppDbcontext _context = context;
    public async Task<Result<TokenResponse>> Handle(GenerateTokenQuery query, CancellationToken ct)
    {
        var userResponse = await _identityService.AuthenticateAsync(query.Email, query.Password);

        if (userResponse.IsError)
        {
            return userResponse.Errors;
        }

        // §الموظف الموقوف مينفعش ياخد توكن.
        var activeResult = await _context.EnsureAccountIsActiveAsync(userResponse.Value.UserId, ct);

        if (activeResult.IsError)
        {
            return activeResult.Errors;
        }

        var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(userResponse.Value, ct);

        if (generateTokenResult.IsError)
        {
            _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Discription);

            return generateTokenResult.Errors;
        }

        return generateTokenResult.Value;
    }
}