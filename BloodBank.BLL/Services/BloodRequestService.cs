using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;
public class BloodRequestService(IBloodRequestRepository requests, IUserRepository users) : IBloodRequestService
{
    public Task<List<BloodRequest>> GetAllAsync() => requests.GetAllAsync();
    public async Task<Guid?> CreateAsync(CreateBloodRequestDto dto)
    {
        var receiver = await users.GetByIdAsync(dto.ReceiverId);
        var donor = await users.GetByIdAsync(dto.DonorId);
        if (receiver?.Role != "Receiver" || donor?.Role != "Donor") return null;
        if (dto.RequiredDate.Date < DateTime.UtcNow.Date || dto.Quantity < 1) return Guid.Empty;
        var item = new BloodRequest {
            ReceiverId=dto.ReceiverId, DonorId=dto.DonorId, BloodGroup=dto.BloodGroup,
            Quantity=dto.Quantity, HospitalName=dto.HospitalName, HospitalLocation=dto.HospitalLocation,
            RequiredDate=dto.RequiredDate, ContactNumber=dto.ContactNumber,
            AdditionalInformation=dto.AdditionalInformation, Status="Pending", CreatedAt=DateTime.UtcNow
        };
        await requests.AddAsync(item);
        return item.Id;
    }
    public async Task<bool> ChangeStatusAsync(Guid id, string status)
    {
        var item = await requests.GetByIdAsync(id);
        if (item == null) return false;
        item.Status=status;
        await requests.UpdateAsync(item);
        return true;
    }
    public Task<List<BloodRequest>> GetForDonorAsync(Guid id) => requests.GetForDonorAsync(id);
    public Task<List<BloodRequest>> GetForReceiverAsync(Guid id) => requests.GetForReceiverAsync(id);
}
