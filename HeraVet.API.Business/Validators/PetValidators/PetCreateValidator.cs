using FluentValidation;
using HeraVet.API.Core.DTOs.Pet;
 
namespace HeraVet.API.Business.Validators;
 
public class PetCreateValidator : AbstractValidator<PetCreateDto>
{
  public PetCreateValidator()
  {
    RuleFor(x => x.Name)
      .NotEmpty().WithMessage("Hayvan adi bos birakilamaz.")
      .MaximumLength(100).WithMessage("Hayvan adi 100 karakterden uzun olamaz.");
 
    RuleFor(x => x.Species)
      .NotNull().WithMessage("Tur secimi zorunludur.");
 
    RuleFor(x => x.Breed)
      .NotEmpty().WithMessage("Cins bos birakilamaz.")
      .MaximumLength(100).WithMessage("Cins 100 karakterden uzun olamaz.");
 
    RuleFor(x => x.Gender)
      .NotEmpty().WithMessage("Cinsiyet bos birakilamaz.");
 
    RuleFor(x => x.BirthDate)
      .NotEmpty().WithMessage("Dogum tarihi bos birakilamaz.")
      .LessThan(DateTime.Now).WithMessage("Dogum tarihi gecmiste olmalidir.");
 
    RuleFor(x => x.Weight)
      .GreaterThan(0).WithMessage("Agirlik 0'dan buyuk olmalidir.")
      .When(x => x.Weight.HasValue);
  }
}
