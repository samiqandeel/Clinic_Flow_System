using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.Application.Features.Clinics.Mappers;
using ClinicFlow.Application.Features.Clinics.Queries.GetClinics;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Employee;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetMyClinics;

public class GetMyClinicsQueryHandler(
    IAppDbcontext context,
    IUser user
    )
    : IRequestHandler<GetMyClinicsQuery, Result<List<ClinicDto>>>
{
    private readonly IAppDbcontext _context = context;
    private readonly IUser _user = user;

    public async Task<Result<List<ClinicDto>>> Handle(GetMyClinicsQuery query, CancellationToken ct)
    {
        // ‏مين أنا؟ من الـ token (UserId)، مش من حاجة العميل بيبعتها.
        if (!Guid.TryParse(_user.Id, out var employeeId))
        {
            return ApplicationErrors.AuthUnauthorized;
        }

        var employee = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null)
        {
            return ApplicationErrors.EmployeeNotFound;
        }

        if (!employee.IsActive)
        {
            return EmployeeErrors.Inactive;
        }

        var clinics = await _context.Clinics.AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        // ‏القاعدة نفسها بتاعة الدومين: الدكتور كل العيادات، والمساعد عياداته بس.
        // ‏بنفلتر في الذاكرة: عدد العيادات صغير، وعيادات الموظف JSON في الـ DB.
        return clinics.Where(c => employee.CanManage(c.Id)).ToDtos();
    }
}