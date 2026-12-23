using ClinicFlow.domain.Clinics;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public sealed class ClinicSessionConfiguration : IEntityTypeConfiguration<ClinicSession>
{
    public void Configure(EntityTypeBuilder<ClinicSession> builder)
    {
        builder.ToTable("ClinicSessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Date);
        builder.Property(s => s.CurrentNumber);

        builder.Property(s => s.State)
               .HasConversion<string>()
               .HasMaxLength(20);

        // ‏حماية الضغط المتزامن: لو مساعدين ضغطوا "التالي" مع بعض، التاني بياخد DbUpdateConcurrencyException.
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.HasOne<Clinic>()
            .WithMany()
            .HasForeignKey(s => s.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        // ‏جلسة واحدة لكل عيادة في اليوم.
        builder.HasIndex(s => new { s.ClinicId, s.Date }).IsUnique();

        // ‏جلسة مفتوحة واحدة بس لكل عيادة (قاعدة PreviousSessionStillOpen).
        builder.HasIndex(s => s.ClinicId)
            .IsUnique()
            .HasDatabaseName("IX_ClinicSessions_ClinicId_OneOpen")
            .HasFilter("[State] = 'Open'");
    }
}
