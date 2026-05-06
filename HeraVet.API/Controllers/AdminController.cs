using HeraVet.API.Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HeraVet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
  private readonly IAdminService _adminService;

  public AdminController(IAdminService adminService)
    => _adminService = adminService;

  [HttpGet("dashboard")]
  public async Task<IActionResult> Dashboard()
    => Ok(await _adminService.GetDashboardStatsAsync());

  [HttpGet("users")]
  public async Task<IActionResult> GetUsers()
    => Ok(await _adminService.GetAllUsersAsync());

  [HttpGet("users/{id:guid}")]
  public async Task<IActionResult> GetUserById(Guid id)
  {
    var user = await _adminService.GetUserByIdAsync(id);
    if (user is null) return NotFound(new { message = "Kullanıcı bulunamadı." });
    return Ok(user);
  }

  [HttpDelete("users/{id:guid}")]
  public async Task<IActionResult> DeleteUser(Guid id)
  {
    var (success, error) = await _adminService.DeleteUserAsync(id);
    if (!success) return BadRequest(new { message = error });
    return Ok(new { message = "Kullanıcı silindi." });
  }
}
