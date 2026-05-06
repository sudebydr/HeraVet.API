using AutoMapper;
using HeraVet.API.Core.DTOs.Appointment;
using HeraVet.API.Core.DTOs.Blog;
using HeraVet.API.Core.DTOs.BlogCategory;
using HeraVet.API.Core.DTOs.Contact;
using HeraVet.API.Core.DTOs.Doctor;
using HeraVet.API.Core.DTOs.Pet;
using HeraVet.API.Core.Entities;

namespace HeraVet.API.Business.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Pet
            CreateMap<Pet, PetListDto>()
                .ForMember(d => d.Species, o => o.MapFrom(s => s.Species.ToString()))
                .ForMember(d => d.Age, o => o.MapFrom(s => CalculateAge(s.BirthDate)))
                .ForMember(d => d.OwnerFullName, o => o.MapFrom(s =>
                    $"{s.Owner.FirstName} {s.Owner.LastName}"));

            CreateMap<PetCreateDto, Pet>()
                .ForMember(d => d.Species, o => o.MapFrom(s => s.Species!.Value))
                .ForMember(d => d.Weight, o => o.MapFrom(s => s.Weight ?? 0));

            // Appointment — Status enum → ("Pending", "Confirmed", "Completed", "Cancelled")
            CreateMap<Appointment, AppointmentListDto>()
                .ForMember(dest => dest.Status,         opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.PetName,        opt => opt.MapFrom(src => src.Pet.Name))
                .ForMember(dest => dest.PetSpecies,     opt => opt.MapFrom(src => src.Pet.Species.ToString()))
                .ForMember(dest => dest.PetBreed,       opt => opt.MapFrom(src => src.Pet.Breed))
                .ForMember(dest => dest.PetGender,      opt => opt.MapFrom(src => src.Pet.Gender))
                .ForMember(dest => dest.PetBirthDate,   opt => opt.MapFrom(src => src.Pet.BirthDate))
                .ForMember(dest => dest.PetWeight,      opt => opt.MapFrom(src => src.Pet.Weight))
                .ForMember(dest => dest.DoctorFullName, opt => opt.MapFrom(src =>
                    src.Doctor.AppUser.FirstName + " " + src.Doctor.AppUser.LastName))
                .ForMember(dest => dest.DoctorSpecialty, opt => opt.MapFrom(src => src.Doctor.Specialty))
                .ForMember(dest => dest.OwnerFullName,  opt => opt.MapFrom(src =>
                    src.Owner.FirstName + " " + src.Owner.LastName))
                .ForMember(dest => dest.Notes,          opt => opt.MapFrom(src => src.Notes));

            CreateMap<AppointmentCreateDto, Appointment>();

            // Doctor
            CreateMap<Doctor, DoctorListDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src =>
                    src.AppUser.FirstName + " " + src.AppUser.LastName))
                .ForMember(dest => dest.Email,    opt => opt.MapFrom(src => src.AppUser.Email))
                .ForMember(dest => dest.Phone,    opt => opt.MapFrom(src => src.AppUser.PhoneNumber));

            // Blog
            CreateMap<Blog, BlogListDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s =>
                    s.Category != null ? s.Category.Name : string.Empty));
            CreateMap<BlogCreateDto, Blog>();
            CreateMap<BlogUpdateDto, Blog>()
                .ForMember(d => d.Id, o => o.Ignore());

            // BlogCategory
            CreateMap<BlogCategory, BlogCategoryListDto>();
            CreateMap<BlogCategoryCreateDto, BlogCategory>();

            // Contact
            CreateMap<ContactMessage, ContactListDto>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.CreatedAt));
            CreateMap<ContactCreateDto, ContactMessage>();
        }

        private static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
