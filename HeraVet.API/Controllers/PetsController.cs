using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Pet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
 
namespace HeraVet.API.Controllers;
 
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "PetOwner")]
public class PetsController : ControllerBase
{
    private readonly IPetService              _petService;
    private readonly IValidator<PetCreateDto> _createValidator;
    private readonly IValidator<PetUpdateDto> _updateValidator;
 
    public PetsController(
        IPetService              petService,
        IValidator<PetCreateDto> createValidator,
        IValidator<PetUpdateDto> updateValidator)
    {
        _petService      = petService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }
 
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 
    // GET api/pets
    [HttpGet]
    public async Task<IActionResult> GetMyPets()
    {
        var pets = await _petService.GetByOwnerAsync(CurrentUserId);
        return Ok(pets);
    }
 
    // GET api/pets/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var pet = await _petService.GetByIdAsync(id, CurrentUserId);
        if (pet is null) return NotFound(new { message = "Hayvan bulunamadi." });
        return Ok(pet);
    }
 
    // POST api/pets
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PetCreateDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
        var (success, error) = await _petService.CreateAsync(dto, CurrentUserId);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Hayvan basariyla eklendi." });
    }
 
    // PUT api/pets/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PetUpdateDto dto)
    {
        dto.Id = id;
 
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
        var (success, error) = await _petService.UpdateAsync(dto, CurrentUserId);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Hayvan bilgileri guncellendi." });
    }
 
    // DELETE api/pets/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _petService.DeleteAsync(id, CurrentUserId);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Hayvan silindi." });
    }
}
 
