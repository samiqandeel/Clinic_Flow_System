using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.interfaces;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Common.Results;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Common.Security;

public static class EmployeeAccessExtensions
{
    /// <summary>
    /// ‏بتتأكد إن المستخدم الحالي موظف نشط وله صلاحية على العيادة دي.
    /// ‏كل أمر بيخص عيادة (جلسة، حجز...) بينادي عليها في أول الـ Handler.
    /// ‏الدكتور بيعدّي على أي عيادة، والمساعد على عيادته بس (القاعدة نفسها في Employee.EnsureCanManage).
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
}
