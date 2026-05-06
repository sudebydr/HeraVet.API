using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class BlogCategory : EntityBase
{
  public string Name { get; set; } = string.Empty;
  public bool IsActive { get; set; }
  
  
  public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
}
