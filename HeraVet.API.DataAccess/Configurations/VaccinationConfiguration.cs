using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class VaccinationConfiguration : IEntityTypeConfiguration<Vaccination>
{
  public void Configure(EntityTypeBuilder<Vaccination> builder)
  {
    builder.HasKey(v => v.Id);
    builder.Property(v => v.VaccineName).IsRequired().HasMaxLength(200);
    builder.Property(v => v.DoneBy).HasMaxLength(200);
    builder.Property(v => v.BatchNumber).HasMaxLength(100);

    builder.HasOne(v => v.Pet)
      .WithMany()
      .HasForeignKey(v => v.PetId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
