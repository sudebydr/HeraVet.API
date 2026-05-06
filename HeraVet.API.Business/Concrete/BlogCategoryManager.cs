using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.BlogCategory;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class BlogCategoryManager : IBlogCategoryService
{
  private readonly IUnitOfWork _uow;
  private readonly IMapper     _mapper;
 
  public BlogCategoryManager(IUnitOfWork uow, IMapper mapper)
  {
    _uow    = uow;
    _mapper = mapper;
  }
 
  public async Task<IEnumerable<BlogCategoryListDto>> GetAllAsync()
  {
    var cats = await _uow.BlogCategories.GetAllAsync();
    return _mapper.Map<IEnumerable<BlogCategoryListDto>>(cats);
  }
 
  public async Task<(bool Success, string Error)> CreateAsync(BlogCategoryCreateDto dto)
  {
    var exists = await _uow.BlogCategories
      .AnyAsync(c => c.Name == dto.Name);
    if (exists) return (false, "Bu kategori adi zaten mevcut.");
 
    var cat = _mapper.Map<BlogCategory>(dto);
    cat.IsActive = true;
 
    await _uow.BlogCategories.AddAsync(cat);
    await _uow.CompleteAsync();
    return (true, string.Empty);
  }
 
  public async Task<(bool Success, string Error)> UpdateAsync(BlogCategoryUpdateDto dto)
  {
    var cat = await _uow.BlogCategories.GetByIdAsync(dto.Id);
    if (cat is null) return (false, "Kategori bulunamadi.");
 
    cat.Name = dto.Name;
    _uow.BlogCategories.Update(cat);
    await _uow.CompleteAsync();
    return (true, string.Empty);
  }
 
  public async Task<(bool Success, string Error)> DeleteAsync(Guid id)
  {
    var cat = await _uow.BlogCategories.GetByIdAsync(id);
    if (cat is null) return (false, "Kategori bulunamadi.");
 
    cat.IsActive = false;
    _uow.BlogCategories.Update(cat);
    await _uow.CompleteAsync();
    return (true, string.Empty);
  }
}
