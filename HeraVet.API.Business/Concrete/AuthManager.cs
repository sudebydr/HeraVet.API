using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Auth;
using HeraVet.API.Core.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HeraVet.API.Business.Concrete;
 
public class AuthManager : IAuthService
{
    private readonly UserManager<AppUser>   _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IConfiguration        _config;
 
    public AuthManager(
        UserManager<AppUser>   userManager,
        SignInManager<AppUser> signInManager,
        IConfiguration        config)
    {
        _userManager   = userManager;
        _signInManager = signInManager;
        _config        = config;
    }
 
    public async Task<TokenResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !user.IsActive) return null;
 
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded) return null;
 
        var roles = await _userManager.GetRolesAsync(user);
        var role  = roles.FirstOrDefault() ?? "PetOwner";
        var token = GenerateJwtToken(user, role);
 
        return new TokenResponseDto
        {
            Token    = token,
            Role     = role,
            UserId   = user.Id.ToString(),
            Email    = user.Email!,
            FullName = $"{user.FirstName} {user.LastName}",
            Expiry   = DateTime.UtcNow.AddHours(8)
        };
    }
 
    public async Task<(bool Success, string[] Errors)> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
            return (false, new[] { "Bu e-posta adresi zaten kayitli." });
 
        var user = new AppUser
        {
            Id             = Guid.NewGuid(),
            UserName       = dto.Email,
            Email          = dto.Email,
            FirstName      = dto.FirstName,
            LastName       = dto.LastName,
            PhoneNumber    = dto.PhoneNumber ?? string.Empty,
            EmailConfirmed = true,
            IsActive       = true
        };
 
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return (false, result.Errors.Select(e => e.Description).ToArray());
 
        await _userManager.AddToRoleAsync(user, "PetOwner");
        return (true, Array.Empty<string>());
    }
 
    private string GenerateJwtToken(AppUser user, string role)
    {
        var key   = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
 
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(ClaimTypes.NameIdentifier,     user.Id.ToString()),
            new Claim(ClaimTypes.Role,               role),
            new Claim("fullName", $"{user.FirstName} {user.LastName}"),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString())
        };
 
        var token = new JwtSecurityToken(
            issuer:             _config["Jwt:Issuer"],
            audience:           _config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );
 
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


