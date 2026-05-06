namespace HeraVet.API.Core.DTOs.Admin;

public class UserListDto
{
  public Guid Id  { get; set; }
  public string FullName { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string PhoneNumber { get; set; } = string.Empty;
  public bool IsActive { get; set; } = true;
  public DateTime CreatedAt { get; set; }
  public int PetCount { get; set; }
  public int AppointmentCount { get; set; }
 
  
}
