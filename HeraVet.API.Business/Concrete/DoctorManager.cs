using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Doctor;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Identity;
using HeraVet.API.Core.Interfaces;
using Microsoft.AspNetCore.Identity;
 
namespace HeraVet.API.Business.Concrete;
 
public class DoctorManager : IDoctorService
{
    private readonly IUnitOfWork          _uow;
    private readonly IMapper              _mapper;
    private readonly UserManager<AppUser> _userManager;
 
    public DoctorManager(
        IUnitOfWork          uow,
        IMapper              mapper,
        UserManager<AppUser> userManager)
    {
        _uow         = uow;
        _mapper      = mapper;
        _userManager = userManager;
    }
 
    public async Task<IEnumerable<DoctorListDto>> GetAllActiveAsync()
    {
        var doctors = await _uow.Doctors.GetActiveDoctorsAsync();
        return _mapper.Map<IEnumerable<DoctorListDto>>(doctors);
    }
 
    public async Task<IEnumerable<DoctorListDto>> GetAllAsync()
    {
        var doctors = await _uow.Doctors.GetAllAsync();
        var result  = new List<DoctorListDto>();
 
        foreach (var d in doctors)
        {
            var full = await _uow.Doctors.GetWithUserAsync(d.Id);
            if (full is not null)
                result.Add(_mapper.Map<DoctorListDto>(full));
        }
 
        return result;
    }
 
    public async Task<DoctorListDto?> GetByIdAsync(Guid id)
    {
        var doctor = await _uow.Doctors.GetWithUserAsync(id);
        return doctor is null ? null : _mapper.Map<DoctorListDto>(doctor);
    }
 
    public async Task<DoctorListDto?> GetDoctorByUserIdAsync(Guid userId)
    {
        var doctor = await _uow.Doctors.FirstOrDefaultAsync(d => d.AppUserId == userId);
        if (doctor is null) return null;
        var full = await _uow.Doctors.GetWithUserAsync(doctor.Id);
        return full is null ? null : _mapper.Map<DoctorListDto>(full);
    }
 

    public async Task<(bool Success, string[] Errors)> CreateAsync(DoctorCreateDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            return (false, new[] { "Bu e-posta adresi zaten kayitli." });
 
        var user = new AppUser
        {
            Id             = Guid.NewGuid(),
            UserName       = dto.Email,
            Email          = dto.Email,
            FirstName      = dto.FirstName,
            LastName       = dto.LastName,
            PhoneNumber    = dto.PhoneNumber,
            EmailConfirmed = true,
            IsActive       = true
        };
 
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return (false, result.Errors.Select(e => e.Description).ToArray());
 
        await _userManager.AddToRoleAsync(user, "Vet");

        try
        {
            var doctor = new Doctor
            {
                AppUserId = user.Id,
                Specialty = dto.Specialty,
                Title     = dto.Title,
                Biography = dto.Biography,
                PhotoUrl  = string.IsNullOrWhiteSpace(dto.PhotoUrl)
                                ? "/uploads/default-vet.png"
                                : dto.PhotoUrl,
                IsActive  = true
            };

            await _uow.Doctors.AddAsync(doctor);
            await _uow.CompleteAsync();
            return (true, Array.Empty<string>());
        }
        catch (Exception ex)
        {
            await _userManager.DeleteAsync(user);
            return (false, new[] { "Hekim kaydi olusturulamadi: " + ex.Message });
        }
    }
 
    public async Task<(bool Success, string Error)> UpdateAsync(DoctorUpdateDto dto)
    {
      var doctor = await _uow.Doctors.GetWithUserAsync(dto.Id);
      if (doctor is null) return (false, "Hekim bulunamadi.");

      doctor.Specialty = dto.Specialty;
      doctor.Title     = dto.Title;
      doctor.Biography = dto.Biography;
      doctor.PhotoUrl  = dto.PhotoUrl;
      doctor.IsActive  = dto.IsActive;

      if (!string.IsNullOrWhiteSpace(dto.Email))
      {
        doctor.AppUser.Email       = dto.Email;
        doctor.AppUser.UserName    = dto.Email;
        doctor.AppUser.NormalizedEmail    = dto.Email.ToUpperInvariant();
        doctor.AppUser.NormalizedUserName = dto.Email.ToUpperInvariant();
      }

      if (!string.IsNullOrWhiteSpace(dto.Phone))
        doctor.AppUser.PhoneNumber = dto.Phone;

      _uow.Doctors.Update(doctor);
      await _uow.CompleteAsync();
      return (true, string.Empty);
    }
 
    public async Task<(bool Success, string Error)> DeleteAsync(Guid id)
    {
        var doctor = await _uow.Doctors.GetByIdAsync(id);
        if (doctor is null) return (false, "Hekim bulunamadi.");
        
        doctor.IsActive = false;
        _uow.Doctors.Update(doctor);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }
}
