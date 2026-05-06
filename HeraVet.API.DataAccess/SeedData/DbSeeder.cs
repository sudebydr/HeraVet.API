using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using HeraVet.API.Core.Identity;
using HeraVet.API.DataAccess.Context;
 
namespace HeraVet.API.DataAccess.SeedData
{
    public static class DbSeeder
    { 
      public static async Task SeedAsync(
        AppDbContext db,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IConfiguration config) 
      {
            await db.Database.MigrateAsync();
            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager, config); 
      }
      
      private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager) 
      { 
        foreach (var role in new[] { "Admin", "Vet", "PetOwner" }) 
          if (!await roleManager.RoleExistsAsync(role)) 
            await roleManager.CreateAsync(new IdentityRole<Guid>(role)); 
      }

      
      private static async Task SeedAdminAsync(
        UserManager<AppUser> userManager, 
        IConfiguration config)
      
        { 
          
          var email= config["AdminSettings:Email"] 
                     ?? throw new InvalidOperationException(
                       "AdminSettings:Email appsettings'de tanımlı değil.");
          
          var password = config["AdminSettings:Password"] 
                         ?? throw new InvalidOperationException(
                           "AdminSettings:Password appsettings'de tanımlı değil.");
          
          
          if (await userManager.FindByEmailAsync(email) != null) return;
          
          var admin = new AppUser 
          { 
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FirstName = "Site",
            LastName = "Admin",
            EmailConfirmed = true,
            IsActive = true 
          }; 
          
          var result = await userManager.CreateAsync(admin, password);
          
          if (result.Succeeded) 
            await userManager.AddToRoleAsync(admin, "Admin");
          
          else 
          { 
            var errors = string.Join(", ", result.Errors.Select(e => e.Description)); 
            throw new InvalidOperationException($"Admin oluşturulamadı: {errors}"); 
          } 
        }
      
    }
}
 
