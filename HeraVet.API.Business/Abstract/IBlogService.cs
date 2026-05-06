using HeraVet.API.Core.DTOs.Blog;

namespace HeraVet.API.Business.Abstract;

public interface IBlogService
{
  Task<IEnumerable<BlogListDto>> GetAllAsync();
  Task<BlogListDto?> GetByIdAsync(Guid id);
  Task<IEnumerable<BlogListDto>> GetPopularAsync(int count = 5);   
  Task IncrementViewCountAsync(Guid id);                          
  Task<(bool Success, string Error)> CreateAsync(BlogCreateDto dto);
  Task<(bool Success, string Error)> UpdateAsync(BlogUpdateDto dto);
  Task<(bool Success, string Error)> DeleteAsync(Guid id);
}
