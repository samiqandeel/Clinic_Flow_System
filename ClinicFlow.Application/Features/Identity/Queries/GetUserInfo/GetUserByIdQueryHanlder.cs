using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Identity.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Identity.Queries.GetUserInfo;

public class GetUserByIdQueryHanlder(ILogger<GetUserByIdQueryHanlder> logger, IIdentityService identityService)
    : IRequestHandler<GetUserByIdQuery, Result<AppUserDto>>
{
    private readonly ILogger<GetUserByIdQueryHanlder> _logger = logger;
    private readonly IIdentityService _identityService = identityService;

    public async Task<Result<AppUserDto>> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var getUserByIdResult = await _identityService.GetUserByIdAsync(request.UserId!);

        if (getUserByIdResult.IsError)
        {
            _logger.LogError("User with Id { UserId }{ErrorDetails}", request.UserId, getUserByIdResult.TopError.Discription);

            return getUserByIdResult.Errors;
        }

        return getUserByIdResult.Value;
    }
}