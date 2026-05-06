using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
 
namespace HeraVet.API.Controllers;
 
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly IAuthService          _authService;
  private readonly IValidator<RegisterDto> _registerValidator;
  private readonly IValidator<LoginDto>    _loginValidator;
 
  public AuthController(
    IAuthService             authService,
    IValidator<RegisterDto>  registerValidator,
    IValidator<LoginDto>     loginValidator)
  {
    _authService       = authService;
    _registerValidator = registerValidator;
    _loginValidator    = loginValidator;
  }
 
  // POST api/auth/register
  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterDto dto)
  {
    var validation = await _registerValidator.ValidateAsync(dto);
    if (!validation.IsValid)
      return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
    var (success, errors) = await _authService.RegisterAsync(dto);
    if (!success)
      return BadRequest(new { errors });
 
    return Ok(new { message = "Kayit basarili." });
  }
 
  // POST api/auth/login
  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginDto dto)
  {
    var validation = await _loginValidator.ValidateAsync(dto);
    if (!validation.IsValid)
      return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
    var result = await _authService.LoginAsync(dto);
    if (result is null)
      return Unauthorized(new { message = "E-posta veya sifre hatali." });
 
    return Ok(result);
  }
}
