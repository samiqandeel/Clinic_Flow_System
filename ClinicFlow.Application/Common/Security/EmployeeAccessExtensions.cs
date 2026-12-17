using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Employee;
using ClinicFlow.domain.Identity;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Common.Security;

public static class EmployeeAccessExtensions
{
    /// <summary>
    /// ‏بتتأكد إن المستخدم الحالي موظف نشط وله صلاحية على العيادة دي.
    /// </summary>
    public static async Task<Result<Success>> EnsureEmployeeCanManageClinicAsync(
        this IAppDbcontext context,
        IUser user,
        Guid clinicId,
        CancellationToken ct)
    {
        // ‏Employee.Id = Id مستخدم الـ Identity، فبنحوّل الـ UserId لـ Guid.
        if (!Guid.TryParse(user.Id, out var employeeId))
        {
            return ApplicationErrors.AuthUnauthorized;
        }

        var employee = await context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null)
        {
            return ApplicationErrors.EmployeeNotFound;
        }

        return employee.EnsureCanManage(clinicId);
    }

    /// <summary>
    /// بتتأكد إن المستخدم الحالي هو الدكتور
    /// </summary>
    public static async Task<Result<Success>> EnsureCurrentUserIsDoctorAsync(
        this IAppDbcontext context,
        IUser user,
        CancellationToken ct)
    {
        if (!Guid.TryParse(user.Id, out var employeeId))
        {
            return ApplicationErrors.AuthUnauthorized;
        }

        var employee = await context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null)
        {
            return ApplicationErrors.EmployeeNotFound;
        }

        if (!employee.IsActive)
        {
            return EmployeeErrors.Inactive;
        }

        if (employee.Role != Role.Doctor)
        {
            return ApplicationErrors.AuthAccessDenied;
        }

        return Result.Success;
    }

    /// <summary>
    /// §بتتنادى وقت تسجيل الدخول وتجديد التوكن: الموظف الموقوف مينفعش يدخل.
    /// §مستخدم من غير صف Employee بيعدّي (مش بنمنعه هنا، وأي أمر على عيادة بيرفضه EmployeeNotFound).
    /// </summary>
    public static async Task<Result<Success>> EnsureAccountIsActiveAsync(
        this IAppDbcontext context,
        string userId,
        CancellationToken ct)
    {
        if (!Guid.TryParse(userId, out var employeeId))
        {
            return Result.Success;
        }

        var employee = await context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is not null && !employee.IsActive)
        {
            return EmployeeErrors.Inactive;
        }

        return Result.Success;
    }
}
