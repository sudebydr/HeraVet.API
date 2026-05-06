using HeraVet.API.Core.Common;
using HeraVet.API.Core.Enums;
using HeraVet.API.Core.Identity;

namespace HeraVet.API.Core.Entities;

public class Pet : EntityBase
{
  public string Name { get; set; } = string.Empty;
  public PetSpecies Species { get; set; }
  public string Breed { get; set; } = string.Empty;
  public string Gender { get; set; } = string.Empty;
  public DateTime BirthDate { get; set; }
  public decimal Weight { get; set; }
  public bool IsActive    { get; set; } = true;
  
  public Guid OwnerId { get; set; }
  public AppUser Owner { get; set; } = null!;
  
  public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
  
}
