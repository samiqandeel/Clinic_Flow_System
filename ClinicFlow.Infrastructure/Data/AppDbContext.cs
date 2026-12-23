using System.Reflection;

using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Employee;
using ClinicFlow.domain.Identity;
using ClinicFlow.domain.Patiants;
using ClinicFlow.Infrastructure.Identity;

using MediatR;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
    : IdentityDbContext<AppUser>(options), IAppDbcontext
{
    private readonly IMediator _mediator = mediator;

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Patiant> Patiants => Set<Patiant>();
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ClinicSession> ClinicSessions => Set<ClinicSession>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // ‏إعدادات مشتركة لكل كيانات الدومين.
        foreach (var entityType in builder.Model.GetEntityTypes()
                     .Where(t => typeof(Entity).IsAssignableFrom(t.ClrType))
                     .ToList())
        {
            var entity = builder.Entity(entityType.ClrType);

            if (typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                entity.Property(nameof(AuditableEntity.CreatedBy)).HasMaxLength(256);
                entity.Property(nameof(AuditableEntity.LastModifiedBy)).HasMaxLength(256);
            }

            // ‏قايمة الأحداث في الذاكرة بس، مش جزء من الجدول.
            entity.Ignore(nameof(Entity.domainEvents));
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);

        await DispatchDomainEventsAsync(cancellationToken);

        return result;
    }

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        var domainEntities = ChangeTracker.Entries()
            .Where(e => e.Entity is Entity baseEntity && baseEntity.domainEvents.Count != 0)
            .Select(e => (Entity)e.Entity)
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(e => e.domainEvents)
            .ToList();

        foreach (var domainEvent in domainEvents)
        {
            await _mediator.Publish(domainEvent, cancellationToken);
        }

        foreach (var entity in domainEntities)
        {
            entity.ClearDomainEvents();
        }
    }
}


