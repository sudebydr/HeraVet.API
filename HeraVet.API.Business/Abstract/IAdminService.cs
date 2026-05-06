using HeraVet.API.Core.DTOs.Admin;

namespace HeraVet.API.Business.Abstract;

public interface IAdminService
{
  Task<DashboardStatsDto> GetDashboardStatsAsync();
  Task<IEnumerable<UserListDto>> GetAllUsersAsync();
  Task<UserListDto?> GetUserByIdAsync(Guid id);
  Task<(bool Success, string Error)> DeleteUserAsync(Guid id);
}
