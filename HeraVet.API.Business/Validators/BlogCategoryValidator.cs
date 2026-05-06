using FluentValidation;
using HeraVet.API.Core.DTOs.BlogCategory;

namespace HeraVet.API.Business.Validators;

public class BlogCategoryValidator : AbstractValidator<BlogCategoryCreateDto>
{
  public BlogCategoryValidator()
  {
    RuleFor(x => x.Name)
      .NotEmpty().WithMessage("Kategori adi bos birakilamaz.")
      .MaximumLength(200).WithMessage("Kategori adi 200 karakterden uzun olamaz.");
  }
}
