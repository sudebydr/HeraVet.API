using Microsoft.AspNetCore.Identity;
using HeraVet.API.Core.Entities;
 
namespace HeraVet.API.Core.Identity
{
  public class AppUser : IdentityUser<Guid>
  {
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
 
    
    public Doctor? Doctor { get; set; }
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
   
  }
}
