using BloodBank.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.DAL.Repositories
{
    public interface IProfileRepository
    {
        Task<Profile?> GetByUserIdAsync(Guid userId);

        Task AddAsync(Profile profile);

        Task UpdateAsync(Profile profile);
    }
}
