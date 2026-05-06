namespace HeraVet.API.Core.DTOs.Blog;

public class BlogListDto
{
  public Guid     Id           { get; set; }
  public string   Title        { get; set; } = string.Empty;
  public string   Content      { get; set; } = string.Empty;
  public string   ImageUrl     { get; set; } = string.Empty;
  public Guid?    CategoryId   { get; set; }   
  public string   CategoryName { get; set; }   = string.Empty;
  public DateTime CreatedAt    { get; set; }
  public int      ViewCount    { get; set; }
}
