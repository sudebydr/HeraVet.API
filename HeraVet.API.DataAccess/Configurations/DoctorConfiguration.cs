using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor> 
{
  public void Configure(EntityTypeBuilder<Doctor> builder)
  {
    builder.HasKey(d => d.Id);
    
    builder.Property(d => d.Specialty)
      .IsRequired()
      .HasMaxLength(100);
    
    builder.Property(d=>d.Title)
      .IsRequired()
      .HasMaxLength(100);

    builder.Property(d => d.Biography)
      .IsRequired()
      .HasMaxLength(3000);;
      
    
    builder.Property(d=>d.PhotoUrl)
      .HasMaxLength(500);
    
    builder.HasOne(d => d.AppUser)
      .WithOne(u => u.Doctor)               
      .HasForeignKey<Doctor>(d => d.AppUserId)
      .OnDelete(DeleteBehavior.Restrict);  
      
    
  }
  
}
