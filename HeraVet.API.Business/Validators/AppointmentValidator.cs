using FluentValidation;
using HeraVet.API.Core.DTOs.Appointment;
 
namespace HeraVet.API.Business.Validators;
 
public class AppointmentValidator : AbstractValidator<AppointmentCreateDto>
{
  public AppointmentValidator()
  {
    RuleFor(x => x.PetId)
      .NotEmpty().WithMessage("Hayvan secimi zorunludur.");
 
    RuleFor(x => x.DoctorId)
      .NotEmpty().WithMessage("Hekim secimi zorunludur.");
 
    RuleFor(x => x.AppointmentDate)
      .NotEmpty().WithMessage("Randevu tarihi bos birakilamaz.")
      .GreaterThan(DateTime.Now).WithMessage("Randevu tarihi gelecekte olmalidir.");
  }
}
