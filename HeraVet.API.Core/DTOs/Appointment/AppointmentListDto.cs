namespace HeraVet.API.Core.DTOs.Appointment;

public class AppointmentListDto
{
  public Guid     Id              { get; set; }
  public DateTime AppointmentDate { get; set; }
  public string   Status          { get; set; } = string.Empty;
  public string?  Notes           { get; set; }
  public DateTime CreatedAt       { get; set; }

  public Guid     PetId      { get; set; }
  public string   PetName    { get; set; } = string.Empty;
  public string   PetSpecies { get; set; } = string.Empty;
  public string   PetBreed   { get; set; } = string.Empty;
  public string   PetGender  { get; set; } = string.Empty;
  public DateTime PetBirthDate { get; set; }
  public decimal  PetWeight  { get; set; }

  public Guid   DoctorId        { get; set; }
  public string DoctorFullName  { get; set; } = string.Empty;
  public string DoctorSpecialty { get; set; } = string.Empty;

  public string OwnerFullName { get; set; } = string.Empty;
}
