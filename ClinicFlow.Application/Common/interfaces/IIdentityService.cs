using ClinicFlow.domain.Common.Results;
using ClinicFlow.Application.Features.Identity.Dtos;

namespace ClinicFlow.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(string userId, string? policyName);

    Task<Result<AppUserDto>> AuthenticateAsync(string email, string password);

    Task<Result<AppUserDto>> GetUserByIdAsync(string userId);

    Task<string?> GetUserNameAsync(string userId);

    Task<Result<Created>> CreateUserAsync(string userId, string email, string password, string role);

    // ‏للتعويض: لو حفظ الـ Employee فشل بعد ما المستخدم اتعمل.
    Task<Result<Deleted>> DeleteUserAsync(string userId);

    Task<Result<Updated>> ResetPasswordAsync(string userId, string newPassword);

    // ‏الإيميلات لمجموعة مستخدمين مرة واحدة (المفتاح = userId).
    Task<Dictionary<string, string>> GetUserEmailsAsync(IReadOnlyCollection<string> userIds);

}