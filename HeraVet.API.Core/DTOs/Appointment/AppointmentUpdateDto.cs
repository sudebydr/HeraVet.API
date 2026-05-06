using HeraVet.API.Core.Enums;

namespace HeraVet.API.Core.DTOs.Appointment;

public class AppointmentUpdateDto
{
  public Guid Id { get; set; }
  public AppointmentStatus Status { get; set; }
  public string? Notes { get; set; }
}
