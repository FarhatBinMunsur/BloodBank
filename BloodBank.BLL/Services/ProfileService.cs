using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;

namespace BloodBank.BLL.Services;

public class ProfileService(
    IUserRepository users,
    IProfileRepository profiles) : IProfileService
{
    public async Task<ProfileDTO?> GetProfileAsync(Guid userId)
    {
        var user = await users.GetByIdAsync(userId);

        if (user == null)
            return null;

        var profile = await profiles.GetByUserIdAsync(userId);

        return new ProfileDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            BloodGroup = user.BloodGroup,
            Location = user.Location,
            ProfileImage = profile?.ProfileImage
        };
    }

    public async Task<bool> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateDTO dto)
    {
        var user = await users.GetByIdAsync(userId);

        if (user == null)
            return false;

        user.UserName = dto.UserName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Location = dto.Location;

        await users.UpdateAsync(user);

        var profile = await profiles.GetByUserIdAsync(userId);

        if (profile == null)
        {
            profile = new Profile
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProfileImage = dto.ProfileImage
            };

            await profiles.AddAsync(profile);
        }
        else
        {
            profile.ProfileImage = dto.ProfileImage;

            await profiles.UpdateAsync(profile);
        }

        return true;
    }
}