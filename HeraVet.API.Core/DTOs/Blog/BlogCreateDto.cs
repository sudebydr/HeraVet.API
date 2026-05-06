namespace HeraVet.API.Core.DTOs.Blog;

public class BlogCreateDto
{
  public string Title { get; set; } = string.Empty;
  public string Content { get; set; } = string.Empty;
  public string ImageUrl { get; set; } = string.Empty;
  public Guid CategoryId { get; set; }
 
  
}
