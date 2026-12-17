using BloodBank.DAL.Models;
namespace BloodBank.DAL.Repositories;
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetByRoleAsync(string role);
    Task<List<User>> GetDonorsByBloodGroupAsync(string? bloodGroup);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
    Task<bool> EmailExistsAsync(string email);
    Task<int> CountByRoleAsync(string role);
}
