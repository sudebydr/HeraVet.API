using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IPetRepository : IRepository<Pet>
{
  Task<IEnumerable<Pet>> GetByOwnerIdAsync(Guid ownerId);
  Task<Pet?> GetWithOwnerAsync(Guid id);
  
}
