using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IBlogRepository : IRepository<Blog>
{
  Task<IEnumerable<Blog>> GetAllWithCategoryAsync();
  Task<Blog?> GetByIdWithCategoryAsync(Guid id);
  Task<IEnumerable<Blog>> GetPopularWithCategoryAsync(int count);
}
