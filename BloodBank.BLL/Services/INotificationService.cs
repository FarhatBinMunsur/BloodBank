using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface INotificationService
{
    Task<bool> CreateAsync(Guid requestId, Guid senderId, Guid receiverId);
    Task<List<Notification>> GetForReceiverAsync(Guid receiverId);
    Task<bool> MarkReadAsync(Guid id);

    Task<int> GetUnreadCountAsync(Guid userId);
}
