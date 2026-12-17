using BloodBank.DAL.Models;
namespace BloodBank.DAL.Repositories;
public interface IBloodRequestRepository
{
    Task<BloodRequest?> GetByIdAsync(Guid id);
    Task<List<BloodRequest>> GetAllAsync();
    Task<List<BloodRequest>> GetForDonorAsync(Guid donorId);
    Task<List<BloodRequest>> GetForReceiverAsync(Guid receiverId);
    Task AddAsync(BloodRequest request);
    Task UpdateAsync(BloodRequest request);
    Task DeleteAsync(BloodRequest request);
}
