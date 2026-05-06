using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class MedicalRecord : EntityBase
{
  public Guid   AppointmentId { get; set; }
  public Appointment Appointment { get; set; } = null!;

  public string  RecordType      { get; set; } = string.Empty;
  public string  Complaint       { get; set; } = string.Empty;
  public string  Diagnosis       { get; set; } = string.Empty;
  public string  Treatment       { get; set; } = string.Empty;
  public string? Prescription    { get; set; }
  public string? NextVisitNote   { get; set; }
  public decimal? WeightAtVisit  { get; set; }
  public bool    IsPublished     { get; set; } = false; 

  public ICollection<AppointmentServiceLine> ServiceLines { get; set; } = new List<AppointmentServiceLine>();
  public ICollection<Vaccination>            Vaccinations { get; set; } = new List<Vaccination>();
}
