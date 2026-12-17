using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface IUserService
{
    Task<bool> RegisterAsync(User user);
    Task<List<User>> GetAllAsync();
}
