using BloodBank.DAL.EF;
using BloodBank.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.DAL.Repositories
{
    public class ProfileRepository:IProfileRepository
    {
        private readonly AppDbContext _context;

        public ProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Profile?> GetByUserIdAsync(Guid userId)
        {
            return _context.Profiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task AddAsync(Profile profile)
        {
            await _context.Profiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Profile profile)
        {
            _context.Profiles.Update(profile);
            await _context.SaveChangesAsync();
        }
    }
}
