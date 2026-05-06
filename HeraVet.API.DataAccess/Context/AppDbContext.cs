using System.Reflection;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Context;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) {}
  
  public DbSet<Doctor> Doctors { get; set; }
  public DbSet<Pet> Pets { get; set; }
  public DbSet<Appointment> Appointments { get; set; }
  public DbSet<Blog> Blogs { get; set; }
  public DbSet<ContactMessage> ContactMessages { get; set; }
  public DbSet<BlogCategory> BlogCategories { get; set; }
  public DbSet<ServiceItem> ServiceItems { get; set; }  
  public DbSet<MedicalRecord> MedicalRecords { get; set; }  
  public DbSet<AppointmentServiceLine> ServiceLines { get; set; }  
  public DbSet<Vaccination> Vaccinations { get; set; } 
  
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    
    builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    
    builder.Entity<AppUser>().ToTable("Users"); 
    builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
    builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
    builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
    builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
    builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
    builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
    
    

  }
}

