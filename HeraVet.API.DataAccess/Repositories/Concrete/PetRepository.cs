using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class PetRepository : Repository<Pet>, IPetRepository
{
  
  public PetRepository(AppDbContext context) : base(context)
  {
  }
  
  public async Task<IEnumerable<Pet>> GetByOwnerIdAsync(Guid ownerId)
    => await _context.Pets
      .Include(p => p.Owner)
      .Where(p => p.OwnerId == ownerId && p.IsActive)
      .OrderBy(p => p.Name)
      .ToListAsync();

  
  public async Task<Pet?> GetWithOwnerAsync(Guid id)
    => await _context.Pets
      .Include(p => p.Owner)
      .FirstOrDefaultAsync(p => p.Id == id);
  
}
