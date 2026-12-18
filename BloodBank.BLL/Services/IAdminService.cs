using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface IAdminService {
    Task<List<User>> GetAdminsAsync();
    Task<List<User>> GetNonAdminsAsync(string? role);
    Task<User?> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(User input);
    Task<(bool Success, string? Error)> DeleteAsync(Guid id);
    Task<AdminDashboardDTO?> GetDashboardAsync(Guid id);

}
