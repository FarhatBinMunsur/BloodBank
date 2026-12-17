using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface IReceiverService {
    Task<List<User>> GetDonorsAsync(string? bloodGroup=null);
    Task<User?> GetDonorAsync(Guid id);
    Task<ReceiverDashboardDTO?> GetDashboardAsync(Guid id);

    Task<bool> MarkRequestCompletedAsync(Guid receiverId, Guid requestId);
}
