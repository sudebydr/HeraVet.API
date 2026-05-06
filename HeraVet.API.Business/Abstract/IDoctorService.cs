using HeraVet.API.Core.DTOs.Doctor;

namespace HeraVet.API.Business.Abstract;

public interface IDoctorService
{
  Task<IEnumerable<DoctorListDto>> GetAllActiveAsync();
  Task<IEnumerable<DoctorListDto>> GetAllAsync();       
  Task<DoctorListDto?> GetByIdAsync(Guid id);
  Task<DoctorListDto?> GetDoctorByUserIdAsync(Guid userId);  
  Task<(bool Success, string[] Errors)> CreateAsync(DoctorCreateDto dto);
  Task<(bool Success, string Error)> UpdateAsync(DoctorUpdateDto dto);
  Task<(bool Success, string Error)> DeleteAsync(Guid id);
}
