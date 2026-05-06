using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.MedicalRecord;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HeraVet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _service;
    private readonly IDoctorService        _doctorService;

    public MedicalRecordsController(IMedicalRecordService service, IDoctorService doctorService)
    {
        _service       = service;
        _doctorService = doctorService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/medicalrecords/my — PetOwner kendi kayıtları (IsPublished = true olanlar)
    [HttpGet("my")]
    [Authorize(Roles = "PetOwner")]
    public async Task<IActionResult> GetMy()
        => Ok(await _service.GetByOwnerAsync(CurrentUserId));

    // GET api/medicalrecords/by-pet/{petId}
    [HttpGet("by-pet/{petId:guid}")]
    [Authorize(Roles = "PetOwner,Vet,Admin")]
    public async Task<IActionResult> GetByPet(Guid petId)
        => Ok(await _service.GetByPetIdAsync(petId));

    // GET api/medicalrecords/{id}
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "PetOwner,Vet,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var record = await _service.GetByIdAsync(id);
        if (record is null) return NotFound(new { message = "Kayıt bulunamadı." });
        return Ok(record);
    }

    // GET api/medicalrecords/exists/{appointmentId}
    [HttpGet("exists/{appointmentId:guid}")]
    [Authorize(Roles = "Vet")]
    public async Task<IActionResult> Exists(Guid appointmentId)
        => Ok(new { exists = await _service.ExistsForAppointmentAsync(appointmentId) });

    // POST api/medicalrecords — Vet oluşturur
    [HttpPost]
    [Authorize(Roles = "Vet")]
    public async Task<IActionResult> Create([FromBody] MedicalRecordCreateDto dto)
    {
        var doctor = await _doctorService.GetDoctorByUserIdAsync(CurrentUserId);
        if (doctor is null) return NotFound(new { message = "Hekim kaydı bulunamadı." });

        var (success, error) = await _service.CreateAsync(dto, $"Dr. {doctor.FullName}");
        if (!success) return BadRequest(new { message = error });
        return Ok(new { message = "Tıbbi kayıt oluşturuldu." });
    }
    
    // GET api/medicalrecords/all — Admin tüm kayıtları görür
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
      => Ok(await _service.GetAllAsync());

   // PUT api/medicalrecords/{id} — Vet kaydı günceller
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Vet")]
    public async Task<IActionResult> Update(Guid id, [FromBody] MedicalRecordUpdateDto dto)
    {
      var (success, error) = await _service.UpdateAsync(id, dto);
      if (!success) return BadRequest(new { message = error });
      return NoContent();
    }
}
