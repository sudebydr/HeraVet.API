using HeraVet.API.Core.DTOs.Pet;

namespace HeraVet.API.Business.Abstract;

public interface IPetService
{
  Task<IEnumerable<PetListDto>> GetByOwnerAsync(Guid ownerId);
  Task<PetListDto?> GetByIdAsync(Guid id, Guid ownerId);
  Task<(bool Success, string Error)> CreateAsync(PetCreateDto dto, Guid ownerId);
  Task<(bool Success, string Error)> UpdateAsync(PetUpdateDto dto, Guid ownerId);
  Task<(bool Success, string Error)> DeleteAsync(Guid id, Guid ownerId);
}
