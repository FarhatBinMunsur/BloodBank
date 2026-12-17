using BloodBank.DAL.EF;
using BloodBank.DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace BloodBank.DAL.Repositories;
public class BloodRequestRepository : IBloodRequestRepository
{
    private readonly AppDbContext _context;
    public BloodRequestRepository(AppDbContext context) => _context = context;
    public Task<BloodRequest?> GetByIdAsync(Guid id) => _context.BloodRequests.FirstOrDefaultAsync(x => x.Id == id);
    public Task<List<BloodRequest>> GetAllAsync() => _context.BloodRequests.ToListAsync();
    public Task<List<BloodRequest>> GetForDonorAsync(Guid id) =>
        _context.BloodRequests.Include(x => x.Receiver).Where(x => x.DonorId == id).ToListAsync();
    public Task<List<BloodRequest>> GetForReceiverAsync(Guid id) =>
        _context.BloodRequests.Include(x => x.Donor).Where(x => x.ReceiverId == id).OrderByDescending(t=>t.CreatedAt).ToListAsync();
    public async Task AddAsync(BloodRequest request) { await _context.BloodRequests.AddAsync(request); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(BloodRequest request) { _context.BloodRequests.Update(request); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(BloodRequest request) { _context.BloodRequests.Remove(request); await _context.SaveChangesAsync(); }
}
