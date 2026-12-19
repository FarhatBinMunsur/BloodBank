using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
using BloodBank.BLL.DTOs;

namespace BloodBank.BLL.Services;

public class DonorService(
    IBloodRequestRepository requests,
    IUserRepository users,IProfileRepository profilerepo) : IDonorService
{
    public Task<List<BloodRequest>> GetReceivedRequestsAsync(Guid id)
        => requests.GetForDonorAsync(id);


    public async Task<bool> SetAvailabilityAsync(Guid id, bool available)
    {
        var user = await users.GetByIdAsync(id);

        if (user == null || user.Role != "Donor" || user.LastDonate.Value >= DateTime.Now.AddMonths(-3))
            return false;

        user.IsAvailable = available;

        await users.UpdateAsync(user);

        return true;
    }


    public async Task<User?> GetDonorByIdAsync(Guid id)
    {
        var user = await users.GetByIdAsync(id);

        if (user == null || user.Role != "Donor")
            return null;

        return user;
    }

    private const int WaitingDays = 90;

    public async Task<DonorDashboardDTO?> GetDashboardAsync(Guid id)
    {

        var donor = await GetDonorByIdAsync(id);
        var profileinfo = await profilerepo.GetByUserIdAsync(id);

        if (donor == null)
            return null;

        var donorRequests = await requests.GetForDonorAsync(id);

        int accepted = donorRequests.Count(r => r.Status == "Accepted");
        int complete = donorRequests.Count(r => r.Status == "Completed");
        int rejected = donorRequests.Count(r => r.Status == "Rejected");
        int pending = donorRequests.Count(r => r.Status == "Pending");

        DateTime? nextAvailableDate = null;
        bool canDonate = true;

        if (donor.LastDonate.HasValue)
        {
            nextAvailableDate = donor.LastDonate.Value.AddDays(WaitingDays);

            canDonate = DateTime.UtcNow >= nextAvailableDate.Value;
        }

        return new DonorDashboardDTO
        {
            Id = donor.Id,
            UserName = donor.UserName,
            Email = donor.Email,
            BloodGroup = donor.BloodGroup,

            TotalRequests = donorRequests.Count,
            AcceptedRequests = accepted,
            CompletedRequests = complete,
            PendingRequests = pending,
            RejectedRequests= rejected,

            LastDonatedDate = donor.LastDonate,
            NextAvailableDate = nextAvailableDate,
            CanDonate = canDonate,

            IsReady = canDonate && donor.IsAvailable,

            ProfileImage = profileinfo?.ProfileImage
        };
    }



    public async Task<DonationHistoryDTO> GetDonationHistoryAsync(Guid donorId)
    {
        var request = await requests.GetForDonorAsync(donorId);

        var completedDonations = request
            .Where(r => r.Status == "Completed")
            .OrderByDescending(r => r.RequiredDate)
            .Select(r => new DonationHistoryItemDTO
            {
                RequestId = r.Id,
                DonationDate = r.RequiredDate,
                ReceiverName = r.Receiver.UserName,
                Status = r.Status
            })
            .ToList();

        var donor = await users.GetByIdAsync(donorId);

        return new DonationHistoryDTO
        {
            TotalDonations = completedDonations.Count,
            BloodGroup=donor.BloodGroup,
            Donations = completedDonations
        };
    }


}