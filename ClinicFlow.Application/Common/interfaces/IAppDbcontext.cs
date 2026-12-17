using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Employee;
using ClinicFlow.domain.Identity;
using ClinicFlow.domain.Patiants;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Common.Interfaces
{
    public interface IAppDbcontext
    {
        public DbSet<Appointment> Appointments { get; }
        public DbSet<Patiant> Patiants { get; }
        public DbSet<Clinic> Clinics { get; }
        public DbSet<Employee> Employees { get; }
        public DbSet<RefreshToken> RefreshTokens { get; }
        public DbSet<ClinicSession> ClinicSessions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}