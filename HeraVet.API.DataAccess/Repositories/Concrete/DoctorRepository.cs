using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{

  public DoctorRepository(AppDbContext context) : base(context)
  {
  }

  public async Task<IEnumerable<Doctor>> GetActiveDoctorsAsync()
    => await _context.Doctors
      .Include(d => d.AppUser)
      .Where(d => d.IsActive)
      .OrderBy(d => d.AppUser.LastName)
      .ToListAsync();

  

  public async Task<IEnumerable<Doctor>> GetBySpecialtyAsync(string specialty)
    => await _context.Doctors
      .Include(d => d.AppUser)
      .Where(d => d.IsActive && d.Specialty.Contains(specialty))
      .ToListAsync();

  public async Task<Doctor?> GetWithUserAsync(Guid id)
    => await _context.Doctors
      .Include(d => d.AppUser)
      .FirstOrDefaultAsync(d => d.Id == id);
  
}
