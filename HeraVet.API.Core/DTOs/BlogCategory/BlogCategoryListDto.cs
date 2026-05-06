namespace HeraVet.API.Core.DTOs.BlogCategory;

public class BlogCategoryListDto
{
  public Guid Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
}
