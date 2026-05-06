using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IMedicalRecordRepository : IRepository<MedicalRecord>
{
  Task<IEnumerable<MedicalRecord>> GetByOwnerIdAsync(Guid ownerId);
  Task<IEnumerable<MedicalRecord>> GetByPetIdAsync(Guid petId);
  Task<IEnumerable<MedicalRecord>> GetAllWithIncludesAsync();         
  Task<MedicalRecord?>             GetWithDetailsAsync(Guid id);
  Task<bool>                       ExistsForAppointmentAsync(Guid appointmentId);
}
