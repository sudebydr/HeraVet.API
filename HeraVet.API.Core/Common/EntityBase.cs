namespace HeraVet.API.Core.Common;

public abstract class EntityBase
{
  public Guid Id { get; set; } = Guid.CreateVersion7(TimeProvider.System.GetLocalNow());
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  
  
}
