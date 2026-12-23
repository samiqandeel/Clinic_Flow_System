using ClinicFlow.domain.Appointments;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicFlow.Infrastructure.Data.Configuration;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Date);
        builder.Property(a => a.Number);
        builder.Property(a => a.StartTime);
        builder.Property(a => a.EndTime);

        builder.Property(a => a.Status)
               .HasConversion<string>().HasMaxLength(20);

        builder.Property(a => a.Notes)
               .HasMaxLength(500);

        // ‏حماية التعارض: مثلًا إلغاء ونداء على نفس الحجز في نفس اللحظة.
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.HasOne(a => a.Clinic)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // ‏رقم الدور مايتكررش في نفس العيادة واليوم (بيحمي من حجزين في نفس اللحظة).
        builder.HasIndex(a => new { a.ClinicId, a.Date, a.Number })
               .IsUnique();

        // ‏المريض مايحجزش مرتين في نفس العيادة واليوم، طول ما الحجز الأول مستني أو جاري.
        builder.HasIndex(a => new { a.ClinicId, a.Date, a.PatientId })
            .IsUnique()
            .HasDatabaseName("IX_Appointments_ClinicId_Date_PatientId_Active")
            .HasFilter("[Status] <> 'Cancelled' AND [Status] <> 'Completed' AND [Status] <> 'NoShow'");

        builder.HasIndex(a => a.PatientId);
    }
}
