using HeraVet.API.Core.Enums;

namespace HeraVet.API.Core.DTOs.Pet;

public class PetCreateDto
{
  public string Name { get; set; } = string.Empty;
  public PetSpecies? Species { get; set; }
  public string Breed { get; set; } = string.Empty;
  public string Gender { get; set; } = string.Empty;
  public DateTime BirthDate { get; set; }
  public decimal? Weight { get; set; }
  
}
