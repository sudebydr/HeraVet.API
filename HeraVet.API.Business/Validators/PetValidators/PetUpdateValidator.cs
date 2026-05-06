using FluentValidation;
using HeraVet.API.Core.DTOs.Pet;
 
namespace HeraVet.API.Business.Validators;

public class PetUpdateValidator : AbstractValidator<PetUpdateDto>
{
  public PetUpdateValidator()
  {
    RuleFor(x => x.Id)
      .NotEmpty().WithMessage("Guncellenecek hayvanin Id'si bos olamaz.");
 
    Include(new PetCreateValidator());
  }
}

