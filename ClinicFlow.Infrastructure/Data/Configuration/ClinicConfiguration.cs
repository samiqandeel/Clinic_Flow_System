using ClinicFlow.domain.Clinics;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public sealed class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.ToTable("Clinics");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.City)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Address)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.PhoneNumber)
               .HasMaxLength(20);

        // ‏أيام العمل: بنربط الحقل الخاص _workingDays مباشرة، وبنخزّنه JSON في عمود WorkingDays.
        builder.Property<List<DayOfWeek>>("_workingDays")
            .HasColumnName("WorkingDays")
            .HasJsonListConversion()
            .IsRequired();

        builder.Ignore(c => c.WorkingDays);

        builder.HasIndex(c => new { c.Name, c.City }).IsUnique();
    }
}
