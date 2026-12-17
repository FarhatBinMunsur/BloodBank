using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;
public class UserService(IUserRepository repository) : IUserService
{
    public async Task<bool> RegisterAsync(User user)
    {
        if (await repository.EmailExistsAsync(user.Email)) return false;
        user.Id = Guid.NewGuid();
        await repository.AddAsync(user);
        return true;
    }
    public Task<List<User>> GetAllAsync() => repository.GetAllAsync();
}
