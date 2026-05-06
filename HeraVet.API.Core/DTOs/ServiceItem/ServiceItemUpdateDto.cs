namespace HeraVet.API.Core.DTOs.ServiceItem;

public class ServiceItemUpdateDto
{
  public Guid    Id          { get; set; }
  public string  Name        { get; set; } = string.Empty;
  public string  Category    { get; set; } = string.Empty;
  public decimal UnitPrice   { get; set; }
  public string? Description { get; set; }
  public bool    IsActive    { get; set; }
}
