using FluentValidation;
using HeraVet.API.Core.DTOs.Contact;

namespace HeraVet.API.Business.Validators;

public class ContactValidator : AbstractValidator<ContactCreateDto>
{
  public ContactValidator()
  {
    RuleFor(x => x.FullName)
      .NotEmpty().WithMessage("Ad soyad bos birakilamaz.")
      .MaximumLength(150);
 
    RuleFor(x => x.Email)
      .NotEmpty().WithMessage("E-posta bos birakilamaz.")
      .EmailAddress().WithMessage("Gecerli bir e-posta adresi girin.");
 
    RuleFor(x => x.Subject)
      .NotEmpty().WithMessage("Konu bos birakilamaz.")
      .MaximumLength(300);
 
    RuleFor(x => x.Message)
      .NotEmpty().WithMessage("Mesaj bos birakilamaz.");
  }
}
