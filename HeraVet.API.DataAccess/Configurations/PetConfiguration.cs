using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
  public void Configure(EntityTypeBuilder<Pet> builder)
  {
    builder.HasKey(p => p.Id);
    
    builder.Property(p => p.Name)
      .IsRequired()
      .HasMaxLength(100);
    
    builder.Property(p=>p.Breed)
      .HasMaxLength(100);
    
    builder.Property(p=>p.Gender)
      .HasMaxLength(50);
    
    builder.Property(p=>p.Weight)
      .HasColumnType("decimal(5,2)");
    
    builder.HasOne(p=>p.Owner)
      .WithMany(u=> u.Pets)
      .HasForeignKey( p=> p.OwnerId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
