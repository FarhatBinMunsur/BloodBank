using BloodBank.DAL.Models;
namespace BloodBank.DAL.Repositories;
public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(Guid id);
    Task<List<Notification>> GetAllAsync();
    Task<List<Notification>> GetForReceiverAsync(Guid receiverId);
    Task AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);

    Task<int> GetUnreadCountAsync(Guid userId);
}
