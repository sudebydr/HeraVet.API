using HeraVet.API.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HeraVet.API.DataAccess.Configurations;

public class BlogConfiguration : IEntityTypeConfiguration<Blog>
{
  public void Configure(EntityTypeBuilder<Blog> builder)
  {
    builder.HasKey(b => b.Id);
 
    builder.Property(b => b.Title)
      .IsRequired()
      .HasMaxLength(300);
 
    builder.Property(b => b.Content)
      .IsRequired();
 
    builder.Property(b => b.ImageUrl)
      .HasMaxLength(500);

    builder.HasOne(x => x.Category)
      .WithMany(b => b.Blogs)
      .HasForeignKey(x => x.CategoryId);
  }
}
