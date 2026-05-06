using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Contact;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class ContactManager : IContactService
{
  private readonly IUnitOfWork _uow;
  private readonly IMapper     _mapper;
 
  public ContactManager(IUnitOfWork uow, IMapper mapper)
  {
    _uow    = uow;
    _mapper = mapper;
  }
 
  public async Task<(bool Success, string Error)> SendMessageAsync(ContactCreateDto dto)
  {
    var message = _mapper.Map<ContactMessage>(dto);
    await _uow.ContactMessages.AddAsync(message);
    await _uow.CompleteAsync();
    return (true, string.Empty);
  }
  

  public async Task<IEnumerable<ContactListDto>> GetAllAsync()
  {
    var messages = await _uow.ContactMessages.GetAllAsync();
    return _mapper.Map<IEnumerable<ContactListDto>>(
      messages.OrderByDescending(m => m.CreatedAt));
  }
}
