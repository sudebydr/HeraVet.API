using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class ServiceItemConfiguration : IEntityTypeConfiguration<ServiceItem>
{
  public void Configure(EntityTypeBuilder<ServiceItem> builder)
  {
    builder.HasKey(s => s.Id);
    builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
    builder.Property(s => s.Category).IsRequired().HasMaxLength(100);
    builder.Property(s => s.UnitPrice).HasColumnType("decimal(10,2)");
    builder.Property(s => s.Description).HasMaxLength(500);
  }
}
