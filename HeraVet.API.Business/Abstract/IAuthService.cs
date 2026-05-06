using HeraVet.API.Core.DTOs.Auth;

namespace HeraVet.API.Business.Abstract;

public interface IAuthService
{
  Task<TokenResponseDto?> LoginAsync(LoginDto dto);
  Task<(bool Success, string[] Errors)> RegisterAsync(RegisterDto dto);
}
