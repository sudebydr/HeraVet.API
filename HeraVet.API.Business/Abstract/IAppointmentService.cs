using HeraVet.API.Core.DTOs.Appointment;

namespace HeraVet.API.Business.Abstract;

public interface IAppointmentService
{
  Task<IEnumerable<AppointmentListDto>> GetByOwnerAsync(Guid ownerId);
  Task<IEnumerable<AppointmentListDto>> GetByDoctorAsync(Guid doctorId);
  Task<IEnumerable<AppointmentListDto>> GetAllAsync();
  Task<IEnumerable<string>> GetAvailableSlotsAsync(Guid doctorId, DateOnly date);
  Task<(bool Success, string Error)> CreateAsync(AppointmentCreateDto dto, Guid ownerId);
  Task<(bool Success, string Error)> UpdateStatusAsync(AppointmentUpdateDto dto, Guid userId, bool isAdmin);
  Task<(bool Success, string Error)> CancelAsync(Guid id, Guid ownerId);
  Task<(bool Success, string Error)> CompleteAppointmentAsync(Guid appointmentId, Guid userId);
}
