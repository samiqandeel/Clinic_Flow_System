using System.Security.Claims;

using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Identity.Dtos;
using ClinicFlow.domain.Common.Results;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Identity;

public class IdentityService(
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IUserClaimsPrincipalFactory<AppUser> userClaimsPrincipalFactory,
    IAuthorizationService authorizationService) : IIdentityService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    private readonly IUserClaimsPrincipalFactory<AppUser> _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
    private readonly IAuthorizationService _authorizationService = authorizationService;

    public async Task<bool> IsInRoleAsync(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);

        return user is not null && await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<bool> AuthorizeAsync(string userId, string? policyName)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return false;
        }

        // ‏من غير policy معناها: كفاية إن المستخدم موجود.
        if (string.IsNullOrWhiteSpace(policyName))
        {
            return true;
        }

        var principal = await _userClaimsPrincipalFactory.CreateAsync(user);

        var result = await _authorizationService.AuthorizeAsync(principal, policyName);

        return result.Succeeded;
    }

    public async Task<Result<AppUserDto>> AuthenticateAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        // ‏نفس الخطأ في كل حالات الفشل (بريد مش موجود، حساب مقفول، كلمة مرور غلط)،
        // ‏عشان محدش يعرف من الرد إن البريد ده مسجّل عندنا.
        if (user is null)
        {
            return ApplicationErrors.AuthInvalidCredentials;
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return ApplicationErrors.AuthInvalidCredentials;
        }

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            // ‏بيزوّد عدّاد المحاولات الفاشلة، ولما يوصل للحد الحساب بيتقفل مؤقتًا.
            await _userManager.AccessFailedAsync(user);

            return ApplicationErrors.AuthInvalidCredentials;
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        return await ToDtoAsync(user);
    }

    public async Task<Result<AppUserDto>> GetUserByIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return ApplicationErrors.AuthUserNotFound;
        }

        return await ToDtoAsync(user);
    }

    public async Task<string?> GetUserNameAsync(string userId)
    {
        // ‏بيتنادى مع كل request (اللوج)، فبنجيب عمود واحد بس.
        return await _userManager.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.UserName)
            .FirstOrDefaultAsync();

        // Other way 
        //var user = await _userManager.FindByIdAsync(userId);
        //return user?.UserName;
    }

    public async Task<Result<Created>> CreateUserAsync(string userId, string email, string password, string role)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Error.Validation("Auth.UserId.Required", "User Id is required.");
        }

        // ‏نتأكد من الدور الأول، عشان لو مش موجود مننشئش مستخدم من غير ما نحتاج نمسحه.
        if (!await _roleManager.RoleExistsAsync(role))
        {
            return Error.Validation("Auth.RoleNotFound", $"Role '{role}' does not exist.");
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return ApplicationErrors.AuthUserAlreadyExists;
        }

        // ‏الـ Id بنحدده إحنا (نفس Employee.Id)، مش الـ Identity.
        var user = new AppUser
        {
            Id = userId,
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            return ToErrors(createResult);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            // ‏مستخدم من غير دور مينفعش يفضل، فبنمسحه.
            await _userManager.DeleteAsync(user);

            return ToErrors(roleResult);
        }

        return Result.Created;
    }

    public async Task<Result<Deleted>> DeleteUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return ApplicationErrors.AuthUserNotFound;
        }

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            return ToErrors(result);
        }

        return Result.Deleted;
    }

    public async Task<Result<Updated>> ResetPasswordAsync(string userId, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return ApplicationErrors.AuthUserNotFound;
        }

        // ‏بتغيّر كلمة المرور من غير القديمة but with token 
        // ‏لو الكلمة الجديدة مخالفة للسياسة، القديمة بتفضل زي ما هي.
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            return ToErrors(result);
        }

        // ‏لو الحساب كان مقفول بسبب محاولات فاشلة، إعادة التعيين بتفتحه.
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.ResetAccessFailedCountAsync(user);

        return Result.Updated;
    }

    public async Task<Dictionary<string, string>> GetUserEmailsAsync(IReadOnlyCollection<string> userIds)
    {
        var ids = userIds.ToList();

        return await _userManager.Users
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Email ?? string.Empty);
    }

    private async Task<AppUserDto> ToDtoAsync(AppUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = await _userManager.GetClaimsAsync(user);

        return new AppUserDto(user.Id, user.Email ?? string.Empty, roles, claims);
    }

    // ‏بنحوّل أخطاء الـ Identity لأخطاء نظامنا. "المستخدم موجود" بيتحول للخطأ المعروف، والباقي Validation.
    private static List<Error> ToErrors(IdentityResult result)
    {
        return [.. result.Errors
            .Select(e => e.Code is "DuplicateUserName" or "DuplicateEmail"
                ? ApplicationErrors.AuthUserAlreadyExists
                : Error.Validation(e.Code, e.Description))
            .Distinct()];
    }
}
