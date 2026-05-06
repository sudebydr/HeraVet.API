using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class ServiceItem : EntityBase
{
  public string   Name        { get; set; } = string.Empty;
  public string   Category    { get; set; } = string.Empty; 
  public decimal  UnitPrice   { get; set; }
  public string?  Description { get; set; }
  public bool     IsActive    { get; set; } = true;

  public ICollection<AppointmentServiceLine> ServiceLines { get; set; } = new List<AppointmentServiceLine>();
}
