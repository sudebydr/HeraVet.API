namespace HeraVet.API.Core.DTOs.MedicalRecord;

public class MedicalRecordUpdateDto
{
  public string   RecordType    { get; set; } = string.Empty;
  public string   Complaint     { get; set; } = string.Empty;
  public string   Diagnosis     { get; set; } = string.Empty;
  public string   Treatment     { get; set; } = string.Empty;
  public string?  Prescription  { get; set; }
  public string?  NextVisitNote { get; set; }
  public decimal? WeightAtVisit { get; set; }
  public bool     IsPublished   { get; set; }

  public List<ServiceLineInputDto> ServiceLines { get; set; } = new();
  public List<VaccinationUpdateDto> Vaccinations { get; set; } = new();
}

public class VaccinationUpdateDto
{
  public Guid?     Id          { get; set; } 
  public string    VaccineName { get; set; } = string.Empty;
  public DateTime  AdminDate   { get; set; } = DateTime.Today;
  public DateTime? NextDueDate { get; set; }
  public string?   BatchNumber { get; set; }
}
