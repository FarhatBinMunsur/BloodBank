using BloodBank.DAL.EF;
using BloodBank.DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace BloodBank.DAL.Repositories;
public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;
    public NotificationRepository(AppDbContext context) => _context = context;
    public Task<Notification?> GetByIdAsync(Guid id) => _context.Notifications.Include(x => x.Sender).FirstOrDefaultAsync(x => x.Id == id);
    public Task<List<Notification>> GetAllAsync() => _context.Notifications.Include(x => x.Sender).ToListAsync();
    public Task<List<Notification>> GetForReceiverAsync(Guid id) =>
        _context.Notifications.Include(x => x.Sender).Where(x => x.ReceiverId == id).OrderByDescending(x => x.CreatedAt).ToListAsync();
    public async Task AddAsync(Notification item) { await _context.Notifications.AddAsync(item); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Notification item) { _context.Notifications.Update(item); await _context.SaveChangesAsync(); }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await _context.Notifications
            .CountAsync(n => n.ReceiverId == userId && !n.IsRead);
    }
}
