namespace HeraVet.API.Core.DTOs.Pet;

public class PetListDto
{
  public Guid     Id            { get; set; }
  public string   Name          { get; set; } = string.Empty;
  public string   Species       { get; set; } = string.Empty;
  public string   Breed         { get; set; } = string.Empty;
  public int      Age           { get; set; }
  public string   Gender        { get; set; } = string.Empty;
  public decimal? Weight        { get; set; }
  public string   OwnerFullName { get; set; } = string.Empty;
  public DateTime BirthDate     { get; set; }
}
