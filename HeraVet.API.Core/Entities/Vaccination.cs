using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class Vaccination : EntityBase
{
  public Guid   PetId           { get; set; }
  public Pet    Pet             { get; set; } = null!;

  public Guid?  MedicalRecordId { get; set; }
  public MedicalRecord? MedicalRecord { get; set; }

  public string    VaccineName  { get; set; } = string.Empty;
  public DateTime  AdminDate    { get; set; }
  public DateTime? NextDueDate  { get; set; }
  public string?   BatchNumber  { get; set; }
  public string    DoneBy       { get; set; } = string.Empty;
}
