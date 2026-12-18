using BloodBank.BLL.DTOs;

namespace BloodBank.BLL.Services
{
    public interface IProfileService
    {
        Task<ProfileDTO?> GetProfileAsync(Guid userId);

        Task<bool> UpdateProfileAsync(
            Guid userId,
            ProfileUpdateDTO dto
        );
    }
}
