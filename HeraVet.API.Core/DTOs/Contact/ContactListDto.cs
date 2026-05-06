namespace HeraVet.API.Core.DTOs.Contact;

public class ContactListDto
{
  public Guid Id { get; set; }
  public string FullName { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Subject { get; set; } = string.Empty;
  public string Message { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
}
