namespace HeraVet.API.Core.DTOs.Doctor;

public class DoctorUpdateDto
{
  public Guid   Id        { get; set; }
  public string Specialty { get; set; } = string.Empty;
  public string Title     { get; set; } = string.Empty;
  public string Biography { get; set; } = string.Empty;
  public string PhotoUrl  { get; set; } = string.Empty;
  public bool   IsActive  { get; set; }
  public string Email     { get; set; } = string.Empty;
  public string Phone     { get; set; } = string.Empty;
}
