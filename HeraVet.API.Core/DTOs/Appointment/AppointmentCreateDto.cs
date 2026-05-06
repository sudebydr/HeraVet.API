namespace HeraVet.API.Core.DTOs.Appointment;

public class AppointmentCreateDto
{
  public Guid PetId { get; set; }
  public Guid DoctorId { get; set; }
  public DateTime AppointmentDate  { get; set; }
  
}
