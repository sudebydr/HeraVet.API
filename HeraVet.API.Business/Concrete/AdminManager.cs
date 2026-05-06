using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Admin;
using HeraVet.API.Core.Identity;
using HeraVet.API.Core.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace HeraVet.API.Business.Concrete;

public class AdminManager : IAdminService
{
    private readonly IUnitOfWork          _uow;
    private readonly UserManager<AppUser> _userManager;

    public AdminManager(IUnitOfWork uow, UserManager<AppUser> userManager)
    {
        _uow         = uow;
        _userManager = userManager;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var owners       = await _userManager.GetUsersInRoleAsync("PetOwner");
        var doctors      = await _uow.Doctors.GetAllAsync();
        var pets         = await _uow.Pets.GetAllAsync();
        var appointments = await _uow.Appointments.GetAllAsync();

        return new DashboardStatsDto
        {
            TotalUsers          = owners.Count,
            TotalDoctors        = doctors.Count(d => d.IsActive),
            TotalPets           = pets.Count(),
            TotalAppointments   = appointments.Count(),
            PendingAppointments = appointments.Count(a =>
                a.Status == Core.Enums.AppointmentStatus.Pending)
        };
    }

    public async Task<IEnumerable<UserListDto>> GetAllUsersAsync()
    {
        var users  = await _userManager.GetUsersInRoleAsync("PetOwner");
        var result = new List<UserListDto>();

        foreach (var user in users.OrderByDescending(u => u.CreatedAt))
        {
            var pets         = await _uow.Pets.GetByOwnerIdAsync(user.Id);
            var appointments = await _uow.Appointments.GetByOwnerIdAsync(user.Id);

            result.Add(new UserListDto
            {
                Id               = user.Id,
                FullName         = $"{user.FirstName} {user.LastName}",
                Email            = user.Email!,
                PhoneNumber      = user.PhoneNumber ?? string.Empty,
                IsActive         = user.IsActive,
                CreatedAt        = user.CreatedAt,
                PetCount         = pets.Count(),
                AppointmentCount = appointments.Count()
            });
        }

        return result;
    }

    public async Task<UserListDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) return null;

        var pets         = await _uow.Pets.GetByOwnerIdAsync(user.Id);
        var appointments = await _uow.Appointments.GetByOwnerIdAsync(user.Id);

        return new UserListDto
        {
            Id               = user.Id,
            FullName         = $"{user.FirstName} {user.LastName}",
            Email            = user.Email!,
            PhoneNumber      = user.PhoneNumber ?? string.Empty,
            IsActive         = user.IsActive,
            CreatedAt        = user.CreatedAt,
            PetCount         = pets.Count(),
            AppointmentCount = appointments.Count()
        };
    }

    public async Task<(bool Success, string Error)> DeleteUserAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null) return (false, "Kullanıcı bulunamadı.");

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Admin"))
            return (false, "Admin hesabı silinemez.");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

        return (true, string.Empty);
    }
}
