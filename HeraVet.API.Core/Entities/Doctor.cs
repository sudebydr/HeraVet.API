using HeraVet.API.Core.Common;
using HeraVet.API.Core.Identity;

namespace HeraVet.API.Core.Entities;


public class Doctor : EntityBase
{
  public string Specialty { get; set; } = string.Empty;
  public string Title { get; set; } = string.Empty;
  public DateOnly DateOfBirth { get; set; }
  public string Biography { get; set; } = string.Empty;
  public string PhotoUrl { get; set; } = string.Empty;
  public bool IsActive { get; set; } = true;
  
  public Guid AppUserId { get; set; }
  public AppUser AppUser { get; set; } = null!;
  
  public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
  
}
