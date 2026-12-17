using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface IAuthenticationService { Task<User?> LoginAsync(string email, string password); }
