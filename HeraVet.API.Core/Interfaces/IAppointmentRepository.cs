using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IAppointmentRepository : IRepository<Appointment>
{
  Task<IEnumerable<Appointment>> GetByOwnerIdAsync(Guid ownerId);
  Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId);
  Task<IEnumerable<Appointment>> GetWithDetailsAsync();
  Task<Appointment?> GetWithDetailsByIdAsync(Guid id);
}
