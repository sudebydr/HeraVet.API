using HeraVet.API.Core.DTOs.MedicalRecord;

namespace HeraVet.API.Business.Abstract;

public interface IMedicalRecordService
{
  Task<IEnumerable<MedicalRecordListDto>> GetByOwnerAsync(Guid ownerId);
  Task<IEnumerable<MedicalRecordListDto>> GetByPetIdAsync(Guid petId);
  Task<IEnumerable<MedicalRecordListDto>> GetAllAsync();                             
  Task<MedicalRecordListDto?>             GetByIdAsync(Guid id);
  Task<bool>                              ExistsForAppointmentAsync(Guid appointmentId);
  Task<(bool Success, string Error)>      CreateAsync(MedicalRecordCreateDto dto, string doctorFullName);
  Task<(bool Success, string Error)>      UpdateAsync(Guid id, MedicalRecordUpdateDto dto); 
}
