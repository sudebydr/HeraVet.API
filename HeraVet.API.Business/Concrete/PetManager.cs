using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Pet;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class PetManager : IPetService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper     _mapper;

    public PetManager(IUnitOfWork uow, IMapper mapper)
    {
        _uow    = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PetListDto>> GetByOwnerAsync(Guid ownerId)
    {
        var pets = await _uow.Pets.GetByOwnerIdAsync(ownerId);
        return _mapper.Map<IEnumerable<PetListDto>>(pets.Where(p => p.IsActive));
    }

    public async Task<PetListDto?> GetByIdAsync(Guid id, Guid ownerId)
    {
        var pet = await _uow.Pets.GetWithOwnerAsync(id);
        if (pet is null || pet.OwnerId != ownerId || !pet.IsActive) return null;
        return _mapper.Map<PetListDto>(pet);
    }

    public async Task<(bool Success, string Error)> CreateAsync(PetCreateDto dto, Guid ownerId)
    {
        var pet = _mapper.Map<Pet>(dto);
        pet.OwnerId  = ownerId;
        pet.IsActive = true;

        await _uow.Pets.AddAsync(pet);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(PetUpdateDto dto, Guid ownerId)
    {
        var pet = await _uow.Pets.GetByIdAsync(dto.Id);
        if (pet is null)             return (false, "Hayvan bulunamadi.");
        if (pet.OwnerId != ownerId)  return (false, "Bu hayvani duzenleme yetkiniz yok.");
        if (!pet.IsActive)           return (false, "Bu hayvan artik aktif degil.");

        pet.Name      = dto.Name;
        pet.Species   = dto.Species!.Value;
        pet.Breed     = dto.Breed;
        pet.Gender    = dto.Gender;
        pet.BirthDate = dto.BirthDate;
        pet.Weight    = dto.Weight ?? 0;

        _uow.Pets.Update(pet);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Guid id, Guid ownerId)
    {
        var pet = await _uow.Pets.GetByIdAsync(id);
        if (pet is null)            return (false, "Hayvan bulunamadi.");
        if (pet.OwnerId != ownerId) return (false, "Bu hayvani silme yetkiniz yok.");
        
        pet.IsActive = false;
        _uow.Pets.Update(pet);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }
}
