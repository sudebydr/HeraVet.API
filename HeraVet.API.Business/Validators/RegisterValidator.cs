using FluentValidation;
using HeraVet.API.Core.DTOs.Auth;
 
namespace HeraVet.API.Business.Validators;
 
public class RegisterValidator : AbstractValidator<RegisterDto>
{
  public RegisterValidator()
  {
    RuleFor(x => x.FirstName)
      .NotEmpty().WithMessage("Ad bos birakilamaz.")
      .MaximumLength(50).WithMessage("Ad 50 karakterden uzun olamaz.");
 
    RuleFor(x => x.LastName)
      .NotEmpty().WithMessage("Soyad bos birakilamaz.")
      .MaximumLength(50).WithMessage("Soyad 50 karakterden uzun olamaz.");
 
    RuleFor(x => x.Email)
      .NotEmpty().WithMessage("E-posta bos birakilamaz.")
      .EmailAddress().WithMessage("Gecerli bir e-posta adresi girin.");
 
    RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Sifre bos birakilamaz.")
      .MinimumLength(6).WithMessage("Sifre en az 6 karakter olmalidir.")
      .Matches("[0-9]").WithMessage("Sifre en az bir rakam icermelidir.");
  }
}
