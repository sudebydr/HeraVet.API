namespace HeraVet.API.Core.DTOs.Pet;

public class PetUpdateDto : PetCreateDto
{
  public Guid Id { get; set; }
}
