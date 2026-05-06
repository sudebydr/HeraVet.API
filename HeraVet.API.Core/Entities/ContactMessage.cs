using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class ContactMessage : EntityBase
{
  public string FullName { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Message { get; set; } = string.Empty;
  public string Subject { get; set; } = string.Empty;
  
}
