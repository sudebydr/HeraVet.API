using FluentValidation;
using HeraVet.API.Core.DTOs.Blog;

namespace HeraVet.API.Business.Validators;

public class BlogValidator : AbstractValidator<BlogCreateDto>
{
  public BlogValidator()
  {
    RuleFor(x => x.Title)
      .NotEmpty().WithMessage("Blog basligi bos birakilamaz.")
      .MaximumLength(300).WithMessage("Baslik 300 karakterden uzun olamaz.");
 
    RuleFor(x => x.Content)
      .NotEmpty().WithMessage("Blog icerigi bos birakilamaz.");
 
    RuleFor(x => x.CategoryId)
      .NotEmpty().WithMessage("Kategori secimi zorunludur.");
  }
}
