using HeraVet.API.Core.Entities;

namespace HeraVet.API.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
  IAppointmentRepository        Appointments   { get; }
  IPetRepository                Pets           { get; }
  IDoctorRepository             Doctors        { get; }
  IBlogRepository               Blogs          { get; }
  IRepository<ContactMessage>   ContactMessages{ get; }
  IRepository<BlogCategory>     BlogCategories { get; }
  IRepository<ServiceItem>      ServiceItems   { get; }   
  IMedicalRecordRepository      MedicalRecords { get; }   
  IRepository<Vaccination>      Vaccinations   { get; }   
  IRepository<AppointmentServiceLine> ServiceLines { get; } 

  Task<int> CompleteAsync();
}
