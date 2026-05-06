using HeraVet.API.Core.DTOs.ServiceItem;

namespace HeraVet.API.Business.Abstract;

public interface IServiceItemService
{
  Task<IEnumerable<ServiceItemListDto>> GetAllAsync();
  Task<IEnumerable<ServiceItemListDto>> GetActiveAsync();
  Task<ServiceItemListDto?> GetByIdAsync(Guid id);
  Task<(bool Success, string Error)> CreateAsync(ServiceItemCreateDto dto);
  Task<(bool Success, string Error)> UpdateAsync(ServiceItemUpdateDto dto);
  Task<(bool Success, string Error)> DeleteAsync(Guid id);
}
