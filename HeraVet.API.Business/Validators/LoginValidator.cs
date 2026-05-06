using FluentValidation;
using HeraVet.API.Core.DTOs.Auth;

namespace HeraVet.API.Business.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
  public LoginValidator()
  {
    RuleFor(x => x.Email)
      .NotEmpty().WithMessage("E-posta bos birakilamaz.")
      .EmailAddress().WithMessage("Gecerli bir e-posta adresi girin.");
 
    RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Sifre bos birakilamaz.");
  }
}
