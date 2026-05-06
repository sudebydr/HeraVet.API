using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IDoctorRepository : IRepository<Doctor>
{
  Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
  Task<IEnumerable<Doctor>> GetBySpecialtyAsync(string specialty);
  Task<Doctor?> GetWithUserAsync(Guid id);      
}
