using ClinicFlow.domain.Employee;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.FirstName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(e => e.LastName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(e => e.Role)
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(e => e.IsActive);

        // ‏عيادات الموظف: JSON في عمود ClinicIds (الـ Application بتفحصها في الذاكرة).
        builder.Property<List<Guid>>("_clinicIds")
               .HasColumnName("ClinicIds")
               .HasJsonListConversion()
               .IsRequired();

        builder.Ignore(e => e.ClinicIds);
        builder.Ignore(e => e.FullName);
    }
}
