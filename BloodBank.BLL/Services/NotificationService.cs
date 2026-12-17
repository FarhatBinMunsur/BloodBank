using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;
public class NotificationService(INotificationRepository notifications, IBloodRequestRepository requests, IUserRepository users) : INotificationService
{
    public async Task<bool> CreateAsync(Guid requestId, Guid senderId, Guid receiverId)
    {
        var request = await requests.GetByIdAsync(requestId);
        var sender = await users.GetByIdAsync(senderId);
        var receiver = await users.GetByIdAsync(receiverId);
        if (request == null || sender == null || receiver == null) return false;
        string message, title;
        if (sender.Role == "Donor") {
            message = $"Your blood request has been {request.Status} by {sender.UserName}";
            title = $"Request {request.Status}";
        } else {
            message = $"{sender.UserName} sent a BloodRequest for {request.Quantity} Bag blood";
            title = "A new Request";
        }
        await notifications.AddAsync(new Notification {
            SenderId=senderId, ReceiverId=receiverId, BloodRequestId=requestId,
            Title=title, Message=message, Type=request.Status, IsRead=false, CreatedAt=DateTime.Now
        });
        return true;
    }
    public Task<List<Notification>> GetForReceiverAsync(Guid id) => notifications.GetForReceiverAsync(id);
    public async Task<bool> MarkReadAsync(Guid id) {
        var item=await notifications.GetByIdAsync(id);
        if(item==null) return false;
        item.IsRead=true; item.ReadAt=DateTime.UtcNow;
        await notifications.UpdateAsync(item); return true;
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await notifications.GetUnreadCountAsync(userId);
    }
}
