using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class AppointmentServiceLine : EntityBase
{
  public Guid   MedicalRecordId { get; set; }
  public MedicalRecord MedicalRecord { get; set; } = null!;

  public Guid   ServiceItemId  { get; set; }
  public ServiceItem ServiceItem { get; set; } = null!;

  public int     Quantity       { get; set; } = 1;
  public decimal UnitPrice      { get; set; } 

  public decimal LineTotal => Quantity * UnitPrice;
}
