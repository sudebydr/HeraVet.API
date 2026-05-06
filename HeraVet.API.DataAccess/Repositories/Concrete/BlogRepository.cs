using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class BlogRepository : Repository<Blog>, IBlogRepository
{
  public BlogRepository(AppDbContext context) : base(context)
  {
  }

  public async Task<IEnumerable<Blog>> GetAllWithCategoryAsync()
    => await _context.Blogs
      .Include(b => b.Category)
      .OrderByDescending(b => b.CreatedAt)
      .ToListAsync();

  public async Task<Blog?> GetByIdWithCategoryAsync(Guid id)
    => await _context.Blogs
      .Include(b => b.Category)
      .FirstOrDefaultAsync(b => b.Id == id);

  public async Task<IEnumerable<Blog>> GetPopularWithCategoryAsync(int count)
    => await _context.Blogs
      .Include(b => b.Category)
      .OrderByDescending(b => b.ViewCount)
      .Take(count)
      .ToListAsync();
}
