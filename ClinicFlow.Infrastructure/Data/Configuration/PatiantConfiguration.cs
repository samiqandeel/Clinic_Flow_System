using ClinicFlow.domain.Patiants;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public sealed class PatiantConfiguration : IEntityTypeConfiguration<Patiant>
{
    public void Configure(EntityTypeBuilder<Patiant> builder)
    {
        builder.ToTable("Patiants");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        // ‏الموبايل هو هوية المريض: مفيش مريضين بنفس الرقم.
        builder.HasIndex(p => p.PhoneNumber)
               .IsUnique();
    }
}
