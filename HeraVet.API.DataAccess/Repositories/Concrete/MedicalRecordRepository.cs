using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
{
    public MedicalRecordRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<MedicalRecord>> GetByOwnerIdAsync(Guid ownerId)
        => await _context.MedicalRecords
            .Include(m => m.Appointment).ThenInclude(a => a.Pet)
            .Include(m => m.Appointment).ThenInclude(a => a.Doctor).ThenInclude(d => d.AppUser)
            .Include(m => m.ServiceLines).ThenInclude(l => l.ServiceItem)
            .Include(m => m.Vaccinations)
            .Where(m => m.Appointment.OwnerId == ownerId && m.IsPublished)
            .OrderByDescending(m => m.Appointment.AppointmentDate)
            .ToListAsync();

    public async Task<IEnumerable<MedicalRecord>> GetByPetIdAsync(Guid petId)
        => await _context.MedicalRecords
            .Include(m => m.Appointment).ThenInclude(a => a.Pet)
            .Include(m => m.Appointment).ThenInclude(a => a.Doctor).ThenInclude(d => d.AppUser)
            .Include(m => m.ServiceLines).ThenInclude(l => l.ServiceItem)
            .Include(m => m.Vaccinations)
            .Where(m => m.Appointment.PetId == petId)
            .OrderByDescending(m => m.Appointment.AppointmentDate)
            .ToListAsync();

    public async Task<MedicalRecord?> GetWithDetailsAsync(Guid id)
        => await _context.MedicalRecords
            .Include(m => m.Appointment).ThenInclude(a => a.Pet)
            .Include(m => m.Appointment).ThenInclude(a => a.Doctor).ThenInclude(d => d.AppUser)
            .Include(m => m.ServiceLines).ThenInclude(l => l.ServiceItem)
            .Include(m => m.Vaccinations)
            .FirstOrDefaultAsync(m => m.Id == id);
    
    public async Task<IEnumerable<MedicalRecord>> GetAllWithIncludesAsync()
      => await _context.MedicalRecords
        .Include(m => m.Appointment)
        .ThenInclude(a => a!.Pet)
        .Include(m => m.Appointment)
        .ThenInclude(a => a!.Doctor)
        .ThenInclude(d => d!.AppUser)
        .Include(m => m.ServiceLines)
        .ThenInclude(l => l.ServiceItem)
        .Include(m => m.Vaccinations)
        .OrderByDescending(m => m.CreatedAt)
        .ToListAsync();

    public async Task<bool> ExistsForAppointmentAsync(Guid appointmentId)
        => await _context.MedicalRecords.AnyAsync(m => m.AppointmentId == appointmentId);
}
