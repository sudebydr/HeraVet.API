using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HeraVet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UploadController : ControllerBase
{
  private readonly IWebHostEnvironment _env;

  public UploadController(IWebHostEnvironment env)
    => _env = env;

  [HttpPost]
  public async Task<IActionResult> Upload(IFormFile file)
  {
    if (file is null || file.Length == 0)
      return BadRequest(new { message = "Dosya secilmedi." });

    var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
    if (!allowed.Contains(ext))
      return BadRequest(new { message = "Yalnizca resim dosyalari yuklenebilir." });

    if (file.Length > 5 * 1024 * 1024)
      return BadRequest(new { message = "Dosya boyutu 5MB'i gecemez." });

    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
    Directory.CreateDirectory(uploadsFolder);

    var fileName = $"{Guid.NewGuid()}{ext}";
    var filePath = Path.Combine(uploadsFolder, fileName);

    await using var stream = System.IO.File.Create(filePath);
    await file.CopyToAsync(stream);

    return Ok(new { url = $"/uploads/{fileName}" });
  }
}
