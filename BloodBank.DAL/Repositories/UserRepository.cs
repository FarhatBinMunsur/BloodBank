using BloodBank.DAL.EF;
using BloodBank.DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace BloodBank.DAL.Repositories;
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context) => _context = context;
    public Task<User?> GetByIdAsync(Guid id) => _context.Users.FirstOrDefaultAsync(x => x.Id == id);
    public Task<User?> GetByEmailAsync(string email) => _context.Users.FirstOrDefaultAsync(x => x.Email == email);
    public Task<List<User>> GetAllAsync() => _context.Users.ToListAsync();
    public Task<List<User>> GetByRoleAsync(string role) => _context.Users.Where(x => x.Role == role).ToListAsync();
    public Task<List<User>> GetDonorsByBloodGroupAsync(string? bloodGroup) =>
        _context.Users.Where(x => x.Role == "Donor" && (string.IsNullOrEmpty(bloodGroup) || x.BloodGroup == bloodGroup)).ToListAsync();
    public async Task AddAsync(User user) { await _context.Users.AddAsync(user); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(User user) { _context.Users.Update(user); await _context.SaveChangesAsync(); }

    public async Task DeleteAsync(User user)
    {
        // Step 1: Get all blood requests associated with this user
        var bloodRequests = await _context.BloodRequests
            .Where(br =>
                br.DonorId == user.Id ||
                br.ReceiverId == user.Id)
            .ToListAsync();

        // Step 2: Get all related notifications
        var bloodRequestIds = bloodRequests
            .Select(br => br.Id)
            .ToList();

        var notifications = await _context.Notifications
            .Where(n =>
                n.SenderId == user.Id ||
                n.ReceiverId == user.Id ||
                bloodRequestIds.Contains(n.BloodRequestId))
            .ToListAsync();

        // Step 3: Delete notifications first
        _context.Notifications.RemoveRange(notifications);

        // Step 4: Delete associated blood requests
        _context.BloodRequests.RemoveRange(bloodRequests);

        // Step 5: Delete the user
        _context.Users.Remove(user);

        // Step 6: Save all changes together
        await _context.SaveChangesAsync();
    }

    public Task<bool> EmailExistsAsync(string email) => _context.Users.AnyAsync(x => x.Email == email);
    public Task<int> CountByRoleAsync(string role) => _context.Users.CountAsync(x => x.Role == role);
}
