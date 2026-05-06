using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Contact;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace HeraVet.API.Controllers;
 
[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
  private readonly IContactService              _contactService;
  private readonly IValidator<ContactCreateDto> _validator;
 
  public ContactController(
    IContactService              contactService,
    IValidator<ContactCreateDto> validator)
  {
    _contactService = contactService;
    _validator      = validator;
  }
 
  // POST api/contact  
  [HttpPost]
  [AllowAnonymous]
  public async Task<IActionResult> Send([FromBody] ContactCreateDto dto)
  {
    var validation = await _validator.ValidateAsync(dto);
    if (!validation.IsValid)
      return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
    var (success, error) = await _contactService.SendMessageAsync(dto);
    if (!success) return BadRequest(new { message = error });
 
    return Ok(new { message = "Mesajiniz iletildi." });
  }
 
  // GET api/contact  — sadece admin
  [HttpGet]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> GetAll()
    => Ok(await _contactService.GetAllAsync());
}
