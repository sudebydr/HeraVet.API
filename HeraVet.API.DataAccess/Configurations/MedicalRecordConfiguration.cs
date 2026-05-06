using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
  public void Configure(EntityTypeBuilder<MedicalRecord> builder)
  {
    builder.HasKey(m => m.Id);
    builder.Property(m => m.RecordType).IsRequired().HasMaxLength(100);
    builder.Property(m => m.Complaint).IsRequired().HasMaxLength(500);
    builder.Property(m => m.Diagnosis).IsRequired().HasMaxLength(1000);
    builder.Property(m => m.Treatment).IsRequired().HasMaxLength(2000);
    builder.Property(m => m.Prescription).HasMaxLength(2000);
    builder.Property(m => m.NextVisitNote).HasMaxLength(500);
    builder.Property(m => m.WeightAtVisit).HasColumnType("decimal(5,2)");

    builder.HasOne(m => m.Appointment)
      .WithOne()
      .HasForeignKey<MedicalRecord>(m => m.AppointmentId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasMany(m => m.ServiceLines)
      .WithOne(l => l.MedicalRecord)
      .HasForeignKey(l => l.MedicalRecordId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(m => m.Vaccinations)
      .WithOne(v => v.MedicalRecord)
      .HasForeignKey(v => v.MedicalRecordId)
      .OnDelete(DeleteBehavior.SetNull);
  }
}
