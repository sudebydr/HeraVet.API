using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.MedicalRecord;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Enums;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class MedicalRecordManager : IMedicalRecordService
{
    private readonly IUnitOfWork _uow;
    public MedicalRecordManager(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<MedicalRecordListDto>> GetByOwnerAsync(Guid ownerId)
        => (await _uow.MedicalRecords.GetByOwnerIdAsync(ownerId)).Select(ToDto);

    public async Task<IEnumerable<MedicalRecordListDto>> GetByPetIdAsync(Guid petId)
        => (await _uow.MedicalRecords.GetByPetIdAsync(petId)).Select(ToDto);

    public async Task<MedicalRecordListDto?> GetByIdAsync(Guid id)
    {
        var r = await _uow.MedicalRecords.GetWithDetailsAsync(id);
        return r is null ? null : ToDto(r);
    }

    public async Task<bool> ExistsForAppointmentAsync(Guid appointmentId)
        => await _uow.MedicalRecords.ExistsForAppointmentAsync(appointmentId);

    public async Task<(bool Success, string Error)> CreateAsync(
        MedicalRecordCreateDto dto, string doctorFullName)
    {
        var appointment = await _uow.Appointments.GetWithDetailsByIdAsync(dto.AppointmentId);
        if (appointment is null)
            return (false, "Randevu bulunamadı.");
        if (await _uow.MedicalRecords.ExistsForAppointmentAsync(dto.AppointmentId))
            return (false, "Bu randevu için zaten bir tıbbi kayıt mevcut.");

        var record = new MedicalRecord
        {
            AppointmentId = dto.AppointmentId,
            RecordType    = dto.RecordType,
            Complaint     = dto.Complaint,
            Diagnosis     = dto.Diagnosis,
            Treatment     = dto.Treatment,
            Prescription  = dto.Prescription,
            NextVisitNote = dto.NextVisitNote,
            WeightAtVisit = dto.WeightAtVisit,
            IsPublished   = dto.IsPublished
        };

        await _uow.MedicalRecords.AddAsync(record);
        await _uow.CompleteAsync();

        // Hizmet satırları
        foreach (var line in dto.ServiceLines)
        {
            var svcItem = await _uow.ServiceItems.GetByIdAsync(line.ServiceItemId);
            if (svcItem is null) continue;

            await _uow.ServiceLines.AddAsync(new AppointmentServiceLine
            {
                MedicalRecordId = record.Id,
                ServiceItemId   = line.ServiceItemId,
                Quantity        = line.Quantity,
                UnitPrice       = svcItem.UnitPrice  
            });
        }

        // Aşılar
        foreach (var v in dto.Vaccinations.Where(x => !string.IsNullOrWhiteSpace(x.VaccineName)))
        {
            await _uow.Vaccinations.AddAsync(new Vaccination
            {
                PetId           = appointment.PetId,
                MedicalRecordId = record.Id,
                VaccineName     = v.VaccineName,
                AdminDate       = v.AdminDate,
                NextDueDate     = v.NextDueDate,
                BatchNumber     = v.BatchNumber,
                DoneBy          = doctorFullName
            });
        }

        await _uow.CompleteAsync();

        // Tıbbi kayıt oluşturulunca randevuyu tamamlandı olarak işaretle
        appointment.Status = AppointmentStatus.Completed;
        _uow.Appointments.Update(appointment);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    private static MedicalRecordListDto ToDto(MedicalRecord m) => new()
    {
        Id              = m.Id,
        CreatedAt       = m.CreatedAt,
        RecordType      = m.RecordType,
        Complaint       = m.Complaint,
        Diagnosis       = m.Diagnosis,
        Treatment       = m.Treatment,
        Prescription    = m.Prescription,
        NextVisitNote   = m.NextVisitNote,
        WeightAtVisit   = m.WeightAtVisit,
        IsPublished     = m.IsPublished,
        AppointmentId   = m.AppointmentId,
        AppointmentDate = m.Appointment?.AppointmentDate ?? default,
        PetId           = m.Appointment?.PetId ?? default,
        PetName         = m.Appointment?.Pet?.Name ?? string.Empty,
        PetSpecies      = m.Appointment?.Pet?.Species.ToString() ?? string.Empty,
        PetBreed        = m.Appointment?.Pet?.Breed ?? string.Empty,
        DoctorFullName  = m.Appointment?.Doctor?.AppUser is { } u
                            ? $"Dr. {u.FirstName} {u.LastName}" : string.Empty,
        DoctorSpecialty = m.Appointment?.Doctor?.Specialty ?? string.Empty,
        ServiceLines    = m.ServiceLines.Select(l => new ServiceLineDto
        {
            ServiceItemId   = l.ServiceItemId,
            ServiceItemName = l.ServiceItem?.Name ?? string.Empty,
            Category        = l.ServiceItem?.Category ?? string.Empty,
            Quantity        = l.Quantity,
            UnitPrice       = l.UnitPrice,
            LineTotal       = l.LineTotal
        }).ToList(),
        Vaccinations    = m.Vaccinations.Select(v => new VaccinationDto
        {
            Id          = v.Id,
            VaccineName = v.VaccineName,
            AdminDate   = v.AdminDate,
            NextDueDate = v.NextDueDate,
            BatchNumber = v.BatchNumber,
            DoneBy      = v.DoneBy
        }).ToList()
    };
    
    public async Task<IEnumerable<MedicalRecordListDto>> GetAllAsync()
      => (await _uow.MedicalRecords.GetAllWithIncludesAsync()).Select(ToDto);

    public async Task<(bool Success, string Error)> UpdateAsync(Guid id, MedicalRecordUpdateDto dto)
    {
      var record = await _uow.MedicalRecords.GetWithDetailsAsync(id);
      if (record is null) return (false, "Kayıt bulunamadı.");

      record.RecordType    = dto.RecordType;
      record.Complaint     = dto.Complaint;
      record.Diagnosis     = dto.Diagnosis;
      record.Treatment     = dto.Treatment;
      record.Prescription  = dto.Prescription;
      record.NextVisitNote = dto.NextVisitNote;
      record.WeightAtVisit = dto.WeightAtVisit;
      record.IsPublished   = dto.IsPublished;

      // --- ServiceLines güncelle
      var existingLines = record.ServiceLines.ToList();
      foreach (var line in existingLines)
        _uow.ServiceLines.Remove(line);

      foreach (var line in dto.ServiceLines)
      {
        var svcItem = await _uow.ServiceItems.GetByIdAsync(line.ServiceItemId);
        if (svcItem is null) continue;
        await _uow.ServiceLines.AddAsync(new AppointmentServiceLine
        {
          MedicalRecordId = record.Id,
          ServiceItemId   = line.ServiceItemId,
          Quantity        = line.Quantity,
          UnitPrice       = svcItem.UnitPrice
        });
      }

      // --- Vaccinations güncelle ---
      var existingVaccinations = record.Vaccinations.ToList();
      var incomingIds = dto.Vaccinations
        .Where(v => v.Id.HasValue)
        .Select(v => v.Id!.Value)
        .ToHashSet();

      // Gelmeyenleri sil
      foreach (var vac in existingVaccinations.Where(v => !incomingIds.Contains(v.Id)))
        _uow.Vaccinations.Remove(vac);

      // Gelenlerden Id olanları güncelle, Id olmayanları ekle
      var appointment = await _uow.Appointments.GetByIdAsync(record.AppointmentId);
      foreach (var v in dto.Vaccinations.Where(v => !string.IsNullOrWhiteSpace(v.VaccineName)))
      {
        if (v.Id.HasValue)
        {
          var existing = existingVaccinations.FirstOrDefault(x => x.Id == v.Id.Value);
          if (existing is not null)
          {
            existing.VaccineName = v.VaccineName;
            existing.AdminDate   = v.AdminDate;
            existing.NextDueDate = v.NextDueDate;
            existing.BatchNumber = v.BatchNumber;
          }
        }
        else
        {
          await _uow.Vaccinations.AddAsync(new Vaccination
          {
            PetId           = appointment?.PetId ?? default,
            MedicalRecordId = record.Id,
            VaccineName     = v.VaccineName,
            AdminDate       = v.AdminDate,
            NextDueDate     = v.NextDueDate,
            BatchNumber     = v.BatchNumber,
            DoneBy          = string.Empty
          });
        }
      }

      await _uow.CompleteAsync();
      return (true, string.Empty);
    }
    
    
}
