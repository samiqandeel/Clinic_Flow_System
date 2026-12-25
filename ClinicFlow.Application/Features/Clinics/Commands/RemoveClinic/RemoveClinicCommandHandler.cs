using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Common.Security;
using ClinicFlow.domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Clinics.Commands.RemoveClinic;

public class RemoveClinicCommandHandler(
    ILogger<RemoveClinicCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    IUser user
    )
    : IRequestHandler<RemoveClinicCommand, Result<Deleted>>
{
    private readonly ILogger<RemoveClinicCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly IUser _user = user;

    public async Task<Result<Deleted>> Handle(RemoveClinicCommand command, CancellationToken ct)
    {

        var doctorResult = await _context.EnsureCurrentUserIsDoctorAsync(_user, ct);

        if (doctorResult.IsError)
        {
            return doctorResult.Errors;
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == command.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic with id {ClinicId} not found for deletion.", command.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        // ‏أي حجز أو جلسة قديمة بتمنع المسح، عشان سجل الكشوفات يفضل موجود.
        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.ClinicId == command.ClinicId, ct);

        var hasSessions = await _context.ClinicSessions
            .AnyAsync(s => s.ClinicId == command.ClinicId, ct);

        if (hasAppointments || hasSessions)
        {
            _logger.LogWarning("Clinic {ClinicId} cannot be deleted because it has history.", command.ClinicId);

            return ApplicationErrors.CannotDeleteClinicWithHistory;
        }

        // ‏مساعد مربوط بالعيادة دي: لازم يتنقل أو يتوقف الأول. عدد الموظفين صغير فبنفحص في الذاكرة.
        var employees = await _context.Employees.AsNoTracking().ToListAsync(ct);

        if (employees.Any(e => e.ClinicIds.Contains(command.ClinicId)))
        {
            _logger.LogWarning("Clinic {ClinicId} cannot be deleted because it has assigned employees.", command.ClinicId);

            return ApplicationErrors.ClinicHasAssignedEmployees;
        }

        _context.Clinics.Remove(clinic);

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("clinics", ct);

        _logger.LogInformation("Clinic {ClinicId} deleted successfully.", command.ClinicId);

        return Result.Deleted;
    }
}
