using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Appointment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HeraVet.API.Core.Enums;

namespace HeraVet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService              _appointmentService;
    private readonly IDoctorService                   _doctorService;
    private readonly IValidator<AppointmentCreateDto> _createValidator;

    public AppointmentsController(
        IAppointmentService              appointmentService,
        IDoctorService                   doctorService,
        IValidator<AppointmentCreateDto> createValidator)
    {
        _appointmentService = appointmentService;
        _doctorService      = doctorService;
        _createValidator    = createValidator;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


    [HttpGet("available-slots")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] Guid doctorId, [FromQuery] string date)
    {
        if (!DateOnly.TryParse(date, out var parsedDate))
            return BadRequest(new { message = "Geçersiz tarih formatı. Örnek: 2026-05-01" });

        if (parsedDate < DateOnly.FromDateTime(DateTime.Today))
          return BadRequest(new { message = "Geçmiş bir tarih seçilemez." });

        var slots = await _appointmentService.GetAvailableSlotsAsync(doctorId, parsedDate);
        return Ok(slots);
    }

    [HttpGet("my")]
    [Authorize(Roles = "PetOwner")]
    public async Task<IActionResult> GetMyAppointments()
        => Ok(await _appointmentService.GetByOwnerAsync(CurrentUserId));

    [HttpGet("vet")]
    [Authorize(Roles = "Vet")]
    public async Task<IActionResult> GetVetAppointments()
    {
        var doctor = await _doctorService.GetDoctorByUserIdAsync(CurrentUserId);
        if (doctor is null)
            return NotFound(new { message = "Hekim kaydı bulunamadı." });
        return Ok(await _appointmentService.GetByDoctorAsync(doctor.Id));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
        => Ok(await _appointmentService.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "PetOwner")]
    public async Task<IActionResult> Create([FromBody] AppointmentCreateDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

        var (success, error) = await _appointmentService.CreateAsync(dto, CurrentUserId);
        if (!success) return BadRequest(new { message = error });

        return Ok(new { message = "Randevu oluşturuldu." });
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Vet,Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] AppointmentUpdateDto dto)
    {
        dto.Id = id;
        var isAdmin = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Any(c => c.Value == "Admin");
        var (success, error) = await _appointmentService.UpdateStatusAsync(dto, CurrentUserId, isAdmin);
        if (!success) return BadRequest(new { message = error });
        return Ok(new { message = "Randevu durumu güncellendi." });
    }
    
    

  [HttpPut("{id:guid}/complete")]
  [Authorize(Roles = "Vet")]
  public async Task<IActionResult> Complete(Guid id)
  {
    var (success, error) = await _appointmentService.CompleteAppointmentAsync(id, CurrentUserId);
    if (!success) return BadRequest(new { message = error });
    return Ok(new { message = "Randevu tamamlandı." });
  }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "PetOwner")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var (success, error) = await _appointmentService.CancelAsync(id, CurrentUserId);
        if (!success) return BadRequest(new { message = error });
        return Ok(new { message = "Randevu iptal edildi." });
    }
}
