using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;
public class AuthenticationService(IUserRepository users) : IAuthenticationService
{
    public async Task<User?> LoginAsync(string email, string password) {
        var user=await users.GetByEmailAsync(email);
        return user != null && user.Password == password ? user : null;
    }
}
