namespace HeraVet.API.Core.DTOs.Doctor;

public class DoctorCreateDto
{
  public string FirstName { get; set; }  = string.Empty;
  public string LastName { get; set; }  = string.Empty;
  public string Email { get; set; }  = string.Empty;
  public string PhoneNumber { get; set; }  = string.Empty;
  public string Password { get; set; }  = string.Empty;
  public string Specialty { get; set; }  = string.Empty;
  public string  Title       { get; set; } = string.Empty;
  public string PhotoUrl { get; set; }  = string.Empty;
  public string Biography   { get; set; } = string.Empty;
  
}
