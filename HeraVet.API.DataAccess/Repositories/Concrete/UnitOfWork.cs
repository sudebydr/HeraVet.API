using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;
using HeraVet.API.DataAccess.Context;

namespace HeraVet.API.DataAccess.Repositories.Concrete;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private IAppointmentRepository?             _appointments;
    private IPetRepository?                      _pets;
    private IDoctorRepository?                   _doctors;
    private IBlogRepository?                     _blogs;
    private IRepository<ContactMessage>?         _messages;
    private IRepository<BlogCategory>?           _blogCategories;
    private IRepository<ServiceItem>?            _serviceItems;
    private IMedicalRecordRepository?            _medicalRecords;
    private IRepository<Vaccination>?            _vaccinations;
    private IRepository<AppointmentServiceLine>? _serviceLines;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IAppointmentRepository    Appointments
        => _appointments    ??= new AppointmentRepository(_context);
    public IPetRepository            Pets
        => _pets            ??= new PetRepository(_context);
    public IDoctorRepository         Doctors
        => _doctors         ??= new DoctorRepository(_context);
    public IBlogRepository           Blogs
        => _blogs           ??= new BlogRepository(_context);
    public IRepository<ContactMessage> ContactMessages
        => _messages        ??= new Repository<ContactMessage>(_context);
    public IRepository<BlogCategory>   BlogCategories
        => _blogCategories  ??= new Repository<BlogCategory>(_context);
    public IRepository<ServiceItem>  ServiceItems
        => _serviceItems    ??= new Repository<ServiceItem>(_context);
    public IMedicalRecordRepository  MedicalRecords
        => _medicalRecords  ??= new MedicalRecordRepository(_context);
    public IRepository<Vaccination>  Vaccinations
        => _vaccinations    ??= new Repository<Vaccination>(_context);
    public IRepository<AppointmentServiceLine> ServiceLines
        => _serviceLines    ??= new Repository<AppointmentServiceLine>(_context);

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    public void Dispose()                  => _context.Dispose();
}
