using BloodBank.DAL.Models;
using BloodBank.BLL.DTOs;
namespace BloodBank.BLL.Services;
public interface IBloodRequestService
{
    Task<List<BloodRequest>> GetAllAsync();
    Task<Guid?> CreateAsync(CreateBloodRequestDto dto);
    Task<bool> ChangeStatusAsync(Guid id, string status);
    Task<List<BloodRequest>> GetForDonorAsync(Guid id);
    Task<List<BloodRequest>> GetForReceiverAsync(Guid id);
}
