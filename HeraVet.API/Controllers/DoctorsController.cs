using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Doctor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace HeraVet.API.Controllers;
 
[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService              _doctorService;
    private readonly IValidator<DoctorCreateDto> _createValidator;
 
    public DoctorsController(
        IDoctorService              doctorService,
        IValidator<DoctorCreateDto> createValidator)
    {
        _doctorService   = doctorService;
        _createValidator = createValidator;
    }
 
    // GET api/doctors  — genel site
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetActive()
    {
        var doctors = await _doctorService.GetAllActiveAsync();
        return Ok(doctors);
    }
 
    // GET api/doctors/all  — admin paneli
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var doctors = await _doctorService.GetAllAsync();
        return Ok(doctors);
    }
 
    // GET api/doctors/{id}
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);
        if (doctor is null) return NotFound(new { message = "Hekim bulunamadi." });
        return Ok(doctor);
    }
 
    // POST api/doctors  — admin hekim ekler
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] DoctorCreateDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
        var (success, errors) = await _doctorService.CreateAsync(dto);
        if (!success) return BadRequest(new { errors });
 
        return Ok(new { message = "Hekim basariyla eklendi." });
    }
 
    // PUT api/doctors/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DoctorUpdateDto dto)
    {
        dto.Id = id;
        var (success, error) = await _doctorService.UpdateAsync(dto);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Hekim bilgileri guncellendi." });
    }
 
    // DELETE api/doctors/{id}  — pasife alir
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _doctorService.DeleteAsync(id);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Hekim pasife alindi." });
    }
}
 
