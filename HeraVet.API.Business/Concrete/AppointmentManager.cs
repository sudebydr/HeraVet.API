using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Appointment;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Enums;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class AppointmentManager : IAppointmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper     _mapper;

    public AppointmentManager(IUnitOfWork uow, IMapper mapper)
    {
        _uow    = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentListDto>> GetByOwnerAsync(Guid ownerId)
    {
        var list = await _uow.Appointments.GetByOwnerIdAsync(ownerId);
        return _mapper.Map<IEnumerable<AppointmentListDto>>(list);
    }

    public async Task<IEnumerable<AppointmentListDto>> GetByDoctorAsync(Guid doctorId)
    {
        var list = await _uow.Appointments.GetByDoctorIdAsync(doctorId);
        return _mapper.Map<IEnumerable<AppointmentListDto>>(list);
    }

    public async Task<IEnumerable<AppointmentListDto>> GetAllAsync()
    {
        var list = await _uow.Appointments.GetWithDetailsAsync();
        return _mapper.Map<IEnumerable<AppointmentListDto>>(list);
    }

    public async Task<IEnumerable<string>> GetAvailableSlotsAsync(Guid doctorId, DateOnly date)
    {
        var doctor = await _uow.Doctors.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsActive)
            return Enumerable.Empty<string>();

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd   = date.ToDateTime(TimeOnly.MaxValue);

        var existing = await _uow.Appointments.FindAsync(a =>
            a.DoctorId == doctorId &&
            a.AppointmentDate >= dayStart &&
            a.AppointmentDate <= dayEnd &&
            a.Status != AppointmentStatus.Cancelled);

        var bookedMinutes = existing
            .Select(a => a.AppointmentDate.Hour * 60 + a.AppointmentDate.Minute)
            .ToHashSet();

        var slots = new List<string>();
        for (int total = 9 * 60; total < 17 * 60; total += 20)
        {
            bool occupied = bookedMinutes.Any(bm => Math.Abs(bm - total) < 20);
            if (!occupied)
                slots.Add($"{total / 60:D2}:{total % 60:D2}");
        }

        return slots;
    }

    public async Task<(bool Success, string Error)> CreateAsync(AppointmentCreateDto dto, Guid ownerId)
    {
        dto.AppointmentDate = new DateTime(
            dto.AppointmentDate.Year, dto.AppointmentDate.Month, dto.AppointmentDate.Day,
            dto.AppointmentDate.Hour, dto.AppointmentDate.Minute, 0);

        var pet = await _uow.Pets.GetByIdAsync(dto.PetId);
        if (pet is null || pet.OwnerId != ownerId)
            return (false, "Geçersiz hayvan seçimi.");

        var doctor = await _uow.Doctors.GetByIdAsync(dto.DoctorId);
        if (doctor is null || !doctor.IsActive)
            return (false, "Seçilen hekim müsait değil.");

        var windowStart = dto.AppointmentDate.AddMinutes(-19);
        var windowEnd   = dto.AppointmentDate.AddMinutes(19);

        var conflict = await _uow.Appointments.AnyAsync(a =>
            a.DoctorId == dto.DoctorId &&
            a.AppointmentDate >= windowStart &&
            a.AppointmentDate <= windowEnd &&
            a.Status != AppointmentStatus.Cancelled);

        if (conflict)
            return (false, "Seçilen saatte hekim doludur. Lütfen başka bir saat seçin.");

        var appointment = _mapper.Map<Appointment>(dto);
        appointment.OwnerId = ownerId;
        appointment.Status  = AppointmentStatus.Pending;

        await _uow.Appointments.AddAsync(appointment);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    // Onayla / İptal 
    public async Task<(bool Success, string Error)> UpdateStatusAsync(
        AppointmentUpdateDto dto, Guid userId, bool isAdmin)
    {
        var appointment = await _uow.Appointments.GetByIdAsync(dto.Id);
        if (appointment is null) return (false, "Randevu bulunamadı.");

        if (!isAdmin)
        {
            var doctor = await _uow.Doctors.FirstOrDefaultAsync(d => d.AppUserId == userId);
            if (doctor is null) return (false, "Hekim kaydı bulunamadı.");
            if (appointment.DoctorId != doctor.Id)
                return (false, "Bu randevuyu güncelleme yetkiniz yok.");
        }

   
        if (dto.Status == AppointmentStatus.Completed)
            return (false, "Randevuyu tamamlamak için önce tıbbi kayıt giriniz.");


        // Pending   → Confirmed, Cancelled
        // Confirmed → Cancelled
        bool allowed = appointment.Status switch
        {
            AppointmentStatus.Pending   => dto.Status == AppointmentStatus.Confirmed
                                        || dto.Status == AppointmentStatus.Cancelled,
            AppointmentStatus.Confirmed => dto.Status == AppointmentStatus.Cancelled,
            _                           => false
        };

        if (!allowed)
            return (false, $"'{appointment.Status}' durumundan '{dto.Status}' durumuna geçiş yapılamaz.");

        appointment.Status = dto.Status;

        if (!string.IsNullOrWhiteSpace(dto.Notes))
            appointment.Notes = dto.Notes;

        _uow.Appointments.Update(appointment);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    //  Confirmed → Completed
    public async Task<(bool Success, string Error)> CompleteAppointmentAsync(
        Guid appointmentId, Guid userId)
    {
        var appointment = await _uow.Appointments.GetByIdAsync(appointmentId);
        if (appointment is null) return (false, "Randevu bulunamadı.");

        var doctor = await _uow.Doctors.FirstOrDefaultAsync(d => d.AppUserId == userId);
        if (doctor is null) return (false, "Hekim kaydı bulunamadı.");
        if (appointment.DoctorId != doctor.Id)
            return (false, "Bu randevuyu tamamlama yetkiniz yok.");

        if (appointment.Status != AppointmentStatus.Confirmed)
            return (false, "Yalnızca onaylanmış randevular tamamlanabilir.");

        appointment.Status = AppointmentStatus.Completed;
        _uow.Appointments.Update(appointment);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> CancelAsync(Guid id, Guid ownerId)
    {
        var appointment = await _uow.Appointments.GetByIdAsync(id);
        if (appointment is null)            return (false, "Randevu bulunamadı.");
        if (appointment.OwnerId != ownerId) return (false, "Bu randevuyu iptal etme yetkiniz yok.");
        if (appointment.Status == AppointmentStatus.Completed)
            return (false, "Tamamlanmış randevu iptal edilemez.");

        appointment.Status = AppointmentStatus.Cancelled;
        _uow.Appointments.Update(appointment);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }
}
