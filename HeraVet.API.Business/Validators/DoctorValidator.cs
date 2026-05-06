using FluentValidation;
using HeraVet.API.Core.DTOs.Doctor;

namespace HeraVet.API.Business.Validators;

public class DoctorValidator : AbstractValidator<DoctorCreateDto>
{
  public DoctorValidator()
  {
    RuleFor(x => x.FirstName)
      .NotEmpty().WithMessage("Ad bos birakilamaz.")
      .MaximumLength(50);
 
    RuleFor(x => x.LastName)
      .NotEmpty().WithMessage("Soyad bos birakilamaz.")
      .MaximumLength(50);
 
    RuleFor(x => x.Email)
      .NotEmpty().WithMessage("E-posta bos birakilamaz.")
      .EmailAddress().WithMessage("Gecerli bir e-posta adresi girin.");
 
    RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Sifre bos birakilamaz.")
      .MinimumLength(6).WithMessage("Sifre en az 6 karakter olmalidir.")
      .Matches("[0-9]").WithMessage("Sifre en az bir rakam icermelidir.");
 
    RuleFor(x => x.Specialty)
      .NotEmpty().WithMessage("Uzmanlik alani bos birakilamaz.")
      .MaximumLength(100);
 
    RuleFor(x => x.Title)
      .NotEmpty().WithMessage("Unvan bos birakilamaz.")
      .MaximumLength(100);
  }
}
