using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class AppointmentServiceLineConfiguration : IEntityTypeConfiguration<AppointmentServiceLine>
{
  public void Configure(EntityTypeBuilder<AppointmentServiceLine> builder)
  {
    builder.HasKey(l => l.Id);
    builder.Property(l => l.UnitPrice).HasColumnType("decimal(10,2)");
    builder.Ignore(l => l.LineTotal);

    builder.HasOne(l => l.ServiceItem)
      .WithMany(s => s.ServiceLines)
      .HasForeignKey(l => l.ServiceItemId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
