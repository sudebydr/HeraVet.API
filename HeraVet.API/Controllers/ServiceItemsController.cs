using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.ServiceItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HeraVet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceItemsController : ControllerBase
{
  private readonly IServiceItemService _service;
  public ServiceItemsController(IServiceItemService service) => _service = service;

  // GET api/serviceitems — herkes (Vet form için)
  [HttpGet]
  [Authorize(Roles = "Admin,Vet")]
  public async Task<IActionResult> GetAll()
    => Ok(await _service.GetAllAsync());

  // GET api/serviceitems/active — sadece aktifler (Vet'in hizmet seçmesi için)
  [HttpGet("active")]
  [Authorize(Roles = "Admin,Vet")]
  public async Task<IActionResult> GetActive()
    => Ok(await _service.GetActiveAsync());

  // POST api/serviceitems — sadece Admin
  [HttpPost]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> Create([FromBody] ServiceItemCreateDto dto)
  {
    var (success, error) = await _service.CreateAsync(dto);
    if (!success) return BadRequest(new { message = error });
    return Ok(new { message = "Hizmet oluşturuldu." });
  }

  // PUT api/serviceitems
  [HttpPut]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> Update([FromBody] ServiceItemUpdateDto dto)
  {
    var (success, error) = await _service.UpdateAsync(dto);
    if (!success) return BadRequest(new { message = error });
    return Ok(new { message = "Hizmet güncellendi." });
  }

  // DELETE api/serviceitems/{id}
  [HttpDelete("{id:guid}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> Delete(Guid id)
  {
    var (success, error) = await _service.DeleteAsync(id);
    if (!success) return BadRequest(new { message = error });
    return Ok(new { message = "Hizmet pasife alındı." });
  }
}
