namespace HeraVet.API.Core.DTOs.MedicalRecord;

public class MedicalRecordListDto
{
    public Guid     Id              { get; set; }
    public DateTime CreatedAt       { get; set; }
    public string   RecordType      { get; set; } = string.Empty;
    public string   Complaint       { get; set; } = string.Empty;
    public string   Diagnosis       { get; set; } = string.Empty;
    public string   Treatment       { get; set; } = string.Empty;
    public string?  Prescription    { get; set; }
    public string?  NextVisitNote   { get; set; }
    public decimal? WeightAtVisit   { get; set; }
    public bool     IsPublished     { get; set; }

    public Guid     AppointmentId   { get; set; }
    public DateTime AppointmentDate { get; set; }

    public Guid   PetId      { get; set; }
    public string PetName    { get; set; } = string.Empty;
    public string PetSpecies { get; set; } = string.Empty;
    public string PetBreed   { get; set; } = string.Empty;

    public string DoctorFullName  { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;

    public List<ServiceLineDto>  ServiceLines { get; set; } = new();
    public List<VaccinationDto>  Vaccinations { get; set; } = new();

    public decimal GrandTotal => ServiceLines.Sum(l => l.LineTotal);
}

public class ServiceLineDto
{
    public Guid    ServiceItemId   { get; set; }
    public string  ServiceItemName { get; set; } = string.Empty;
    public string  Category        { get; set; } = string.Empty;
    public int     Quantity        { get; set; }
    public decimal UnitPrice       { get; set; }
    public decimal LineTotal       { get; set; }
}

public class VaccinationDto
{
    public Guid      Id          { get; set; }
    public string    VaccineName { get; set; } = string.Empty;
    public DateTime  AdminDate   { get; set; }
    public DateTime? NextDueDate { get; set; }
    public string?   BatchNumber { get; set; }
    public string    DoneBy      { get; set; } = string.Empty;
}
