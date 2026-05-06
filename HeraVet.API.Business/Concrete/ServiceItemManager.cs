using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.ServiceItem;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class ServiceItemManager : IServiceItemService
{
    private readonly IUnitOfWork _uow;
    public ServiceItemManager(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<ServiceItemListDto>> GetAllAsync()
    {
        var items = await _uow.ServiceItems.GetAllAsync();
        return items.OrderBy(i => i.Category).ThenBy(i => i.Name).Select(ToDto);
    }

    public async Task<IEnumerable<ServiceItemListDto>> GetActiveAsync()
    {
        var items = await _uow.ServiceItems.FindAsync(i => i.IsActive);
        return items.OrderBy(i => i.Category).ThenBy(i => i.Name).Select(ToDto);
    }

    public async Task<ServiceItemListDto?> GetByIdAsync(Guid id)
    {
        var item = await _uow.ServiceItems.GetByIdAsync(id);
        return item is null ? null : ToDto(item);
    }

    public async Task<(bool Success, string Error)> CreateAsync(ServiceItemCreateDto dto)
    {
        var item = new ServiceItem
        {
            Name        = dto.Name,
            Category    = dto.Category,
            UnitPrice   = dto.UnitPrice,
            Description = dto.Description,
            IsActive    = true
        };
        await _uow.ServiceItems.AddAsync(item);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(ServiceItemUpdateDto dto)
    {
        var item = await _uow.ServiceItems.GetByIdAsync(dto.Id);
        if (item is null) return (false, "Hizmet bulunamadı.");

        item.Name        = dto.Name;
        item.Category    = dto.Category;
        item.UnitPrice   = dto.UnitPrice;
        item.Description = dto.Description;
        item.IsActive    = dto.IsActive;

        _uow.ServiceItems.Update(item);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Guid id)
    {
        var item = await _uow.ServiceItems.GetByIdAsync(id);
        if (item is null) return (false, "Hizmet bulunamadı.");
        item.IsActive = false;
        _uow.ServiceItems.Update(item);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    private static ServiceItemListDto ToDto(ServiceItem s) => new()
    {
        Id          = s.Id,
        Name        = s.Name,
        Category    = s.Category,
        UnitPrice   = s.UnitPrice,
        Description = s.Description,
        IsActive    = s.IsActive
    };
}
