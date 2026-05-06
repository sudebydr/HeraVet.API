using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class BlogCategoryConfiguration :IEntityTypeConfiguration<BlogCategory>
{
  public void Configure(EntityTypeBuilder<BlogCategory> builder)
  {
    builder.HasKey(x => x.Id);
    
    builder.Property(x => x.CreatedAt)
      .IsRequired();
    
    builder.Property(x => x.IsActive)
      .IsRequired();

    builder.HasQueryFilter(x => x.IsActive);
    
    builder.Property(x => x.Name)
      .IsRequired()
      .HasMaxLength(200);
    
    builder.HasIndex(x => x.Name)
      .IsUnique();
    
    
  }
  
}
