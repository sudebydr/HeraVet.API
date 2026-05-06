namespace HeraVet.API.Core.DTOs.Auth;

public class TokenResponseDto
{
  public string Token { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
  public string UserId { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string FullName { get; set; } = string.Empty;
  public DateTime Expiry { get; set; }
}
