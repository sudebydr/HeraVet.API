using HeraVet.API.Core.DTOs.Contact;

namespace HeraVet.API.Business.Abstract;

public interface IContactService
{
  Task<(bool Success, string Error)> SendMessageAsync(ContactCreateDto dto);
  Task<IEnumerable<ContactListDto>> GetAllAsync();
  
}
