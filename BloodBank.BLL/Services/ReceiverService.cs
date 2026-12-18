using Azure.Core;
using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;
public class ReceiverService(IBloodRequestRepository requests, IUserRepository users,IProfileRepository profileRepository) : IReceiverService
{
    public Task<List<User>> GetDonorsAsync(string? bloodGroup=null) => users.GetDonorsByBloodGroupAsync(bloodGroup);
    public async Task<User?> GetDonorAsync(Guid id) {
        var user=await users.GetByIdAsync(id); return user?.Role=="Donor" ? user : null;
    }

    public async Task<ReceiverDashboardDTO?> GetDashboardAsync(Guid id)
    {
        // Get receiver information
        var receiver = await users.GetByIdAsync(id);

        var profileinfo = await profileRepository.GetByUserIdAsync(id);
        if (receiver == null || receiver.Role != "Receiver")
            return null;

        // Get all requests submitted by this receiver
        var allRequests = await requests.GetForReceiverAsync(id);

        // Get latest 2 requests
        var recentRequests = allRequests
            .OrderByDescending(r => r.CreatedAt)
            .Take(2)
            .Select(r => new ReceiverRecentRequestDTO
            {
                Id = r.Id,
                BloodGroup = r.BloodGroup,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            })
            .ToList();

        return new ReceiverDashboardDTO
        {
            // Receiver information
            Id = receiver.Id,
            UserName = receiver.UserName,
            Email = receiver.Email,
            PhoneNumber = receiver.PhoneNumber,

            // Statistics
            TotalRequests = allRequests.Count,

            PendingRequests = allRequests.Count(
                r => r.Status == "Pending"),

            AcceptedRequests = allRequests.Count(
                r => r.Status == "Accepted"),

            CancelledRequests = allRequests.Count(
                r => r.Status == "Cancelled"),

            // Latest 2 requests
            RecentRequests = recentRequests,
            ProfileImage = profileinfo?.ProfileImage
        };
    }

    public async Task<bool> MarkRequestCompletedAsync(
    Guid receiverId,
    Guid requestId)
    {
        // 1. Find the request
        var request = await requests.GetByIdAsync(requestId);

        if (request == null)
        {
            return false;
        }

        // 2. Make sure this request belongs to this receiver
        if (request.ReceiverId != receiverId)
        {
            return false;
        }

        // 3. Only Accepted requests can be completed
        if (request.Status != "Accepted")
        {
            return false;
        }

        // 4. Find the donor
        var donor = await users.GetByIdAsync(request.DonorId);

        if (donor == null || donor.Role != "Donor")
        {
            return false;
        }

        // 5. Update request status
        request.Status = "Completed";
        //request.CompletedAt = DateTime.UtcNow;

        await requests.UpdateAsync(request);

        // 6. Update donor's last donation date
        donor.LastDonate = DateTime.UtcNow;

        await users.UpdateAsync(donor);

        return true;
    }
}
