using HeraVet.API.Core.Common;

namespace HeraVet.API.Core.Entities;

public class Blog : EntityBase
{
  public string Title { get; set; } = string.Empty;
  public string Content { get; set; } = string.Empty;
  public string ImageUrl { get; set; } = string.Empty;
  public DateTime? UpdatedAt { get; set; } 
  public int ViewCount { get; set; } = 0;
  
  
  public Guid? CategoryId { get; set; }
  public BlogCategory? Category { get; set; }
  
  
}
