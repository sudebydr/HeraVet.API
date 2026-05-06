using HeraVet.API.Core.Common;
using HeraVet.API.Core.Enums;
using HeraVet.API.Core.Identity;

namespace HeraVet.API.Core.Entities;

public class Appointment : EntityBase
{
  public DateTime AppointmentDate { get; set; }
  public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
  public string? Notes { get; set; }
  
  
  public Guid PetId { get; set; }
  public Pet Pet { get; set; } = null!;
  
  public Guid DoctorId { get; set; }
  public Doctor Doctor { get; set; } = null!;
  
  public Guid OwnerId { get; set; }
  public AppUser Owner { get; set; } = null!;
  
}
