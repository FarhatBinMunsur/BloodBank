using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
namespace BloodBank.BLL.Services;
public interface IDonorService {
    Task<List<BloodRequest>> GetReceivedRequestsAsync(Guid id);
    Task<bool> SetAvailabilityAsync(Guid id, bool available);

    Task<User?> GetDonorByIdAsync(Guid id);

    Task<DonorDashboardDTO?>GetDashboardAsync(Guid id);

    Task<DonationHistoryDTO> GetDonationHistoryAsync(Guid donorId);
}
