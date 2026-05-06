using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
{
  
  public AppointmentRepository(AppDbContext context) : base(context)
  {
  }

  public async Task<IEnumerable<Appointment>> GetByOwnerIdAsync(Guid ownerId)
    => await _context.Appointments
      .Include(a => a.Pet)
      .Include(a => a.Owner)
      .Include(a => a.Doctor).ThenInclude(d => d.AppUser)
      .Where(a => a.OwnerId == ownerId)
      .OrderByDescending(a => a.AppointmentDate)
      .ToListAsync();
  
  public async Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId)
    => await _context.Appointments
      .Include(a => a.Pet).ThenInclude(p => p.Owner)
      .Include(a => a.Owner)
      .Include(a => a.Doctor).ThenInclude(d => d.AppUser)
      .Where(a => a.DoctorId == doctorId)
      .OrderByDescending(a => a.AppointmentDate)
      .ToListAsync();
  
  public async Task<IEnumerable<Appointment>> GetWithDetailsAsync()
    => await _context.Appointments
      .Include(a => a.Pet).ThenInclude(p => p.Owner)
      .Include(a => a.Doctor).ThenInclude(d => d.AppUser)
      .OrderByDescending(a => a.AppointmentDate)
      .ToListAsync();


  public async Task<Appointment?> GetWithDetailsByIdAsync(Guid id)
    => await _context.Appointments
      .Include(a => a.Pet).ThenInclude(p => p.Owner)
      .Include(a => a.Doctor).ThenInclude(d => d.AppUser)
      .FirstOrDefaultAsync(a => a.Id == id);
}
