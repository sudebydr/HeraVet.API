namespace HeraVet.API.Core.DTOs.MedicalRecord;

public class MedicalRecordCreateDto
{
  public Guid   AppointmentId  { get; set; }
  public string RecordType     { get; set; } = string.Empty;
  public string Complaint      { get; set; } = string.Empty;
  public string Diagnosis      { get; set; } = string.Empty;
  public string Treatment      { get; set; } = string.Empty;
  public string? Prescription  { get; set; }
  public string? NextVisitNote { get; set; }
  public decimal? WeightAtVisit{ get; set; }
  public bool   IsPublished    { get; set; } = false;

  public List<ServiceLineInputDto> ServiceLines { get; set; } = new();
  public List<VaccinationInputDto> Vaccinations { get; set; } = new();
}

public class ServiceLineInputDto
{
  public Guid ServiceItemId { get; set; }
  public int  Quantity      { get; set; } = 1;
}

public class VaccinationInputDto
{
  public string    VaccineName { get; set; } = string.Empty;
  public DateTime  AdminDate   { get; set; } = DateTime.Today;
  public DateTime? NextDueDate { get; set; }
  public string?   BatchNumber { get; set; }
}
