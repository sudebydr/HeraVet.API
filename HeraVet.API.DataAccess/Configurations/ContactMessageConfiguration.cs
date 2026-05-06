using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
  public void Configure(EntityTypeBuilder<ContactMessage> builder)
  {
    builder.HasKey(c => c.Id);
 
    builder.Property(c => c.FullName)
      .IsRequired()
      .HasMaxLength(150);
 
    builder.Property(c => c.Email)
      .IsRequired()
      .HasMaxLength(200);
 
    builder.Property(c => c.Subject)
      .IsRequired()
      .HasMaxLength(300);
 
    builder.Property(c => c.Message)
      .IsRequired();
  }
}
