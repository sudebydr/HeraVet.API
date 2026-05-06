using HeraVet.API.Core.DTOs.BlogCategory;

namespace HeraVet.API.Business.Abstract;

public interface IBlogCategoryService
{
  Task<IEnumerable<BlogCategoryListDto>> GetAllAsync();
  Task<(bool Success, string Error)> CreateAsync(BlogCategoryCreateDto dto);
  Task<(bool Success, string Error)> UpdateAsync(BlogCategoryUpdateDto dto);
  Task<(bool Success, string Error)> DeleteAsync(Guid id);
}
