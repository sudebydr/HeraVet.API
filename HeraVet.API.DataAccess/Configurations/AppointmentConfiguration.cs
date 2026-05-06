using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
  public void Configure(EntityTypeBuilder<Appointment> builder)
  {
    builder.HasKey(a => a.Id);
    
    builder.HasOne(a => a.Pet)
      .WithMany(p => p.Appointments)
      .HasForeignKey(a => a.PetId)
      .OnDelete(DeleteBehavior.Restrict);
    
    builder.HasOne(a => a.Doctor)
      .WithMany(d => d.Appointments)
      .HasForeignKey(a => a.DoctorId)
      .OnDelete(DeleteBehavior.Restrict);
    
    builder.HasOne(a => a.Owner)
      .WithMany(u => u.Appointments)
      .HasForeignKey(a => a.OwnerId)
      .OnDelete(DeleteBehavior.Restrict);
    
    
  }
}
