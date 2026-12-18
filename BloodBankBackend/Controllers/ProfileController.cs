using BloodBank.BLL.DTOs;
using BloodBank.BLL.Services;
using BloodBank.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodBankBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController(
    IProfileService service,
    IWebHostEnvironment environment) : ControllerBase
{
    private Guid GetUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    // GET: api/Profile
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();

        var profile = await service.GetProfileAsync(userId);

        if (profile == null)
            return NotFound("User not found.");

        return Ok(profile);
    }

    // PUT: api/Profile/Update
    [HttpPut("Update")]
    public async Task<IActionResult> UpdateProfile(
        [FromForm] ProfileUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserId();

        var oldProfile = await service.GetProfileAsync(userId);

        if (oldProfile == null)
            return NotFound("User not found.");

        string? newImagePath = oldProfile.ProfileImage;

        string? newPhysicalPath = null;

        // Upload new image if provided
        if (request.Image != null && request.Image.Length > 0)
        {
            if (request.Image.Length > 2 * 1024 * 1024)
                return BadRequest("Image must be less than 2 MB.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension = Path.GetExtension(
                request.Image.FileName
            ).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Only JPG, PNG and WEBP images are allowed.");

            var folder = Path.Combine(
                environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
                "images",
                "profiles"
            );

            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            newPhysicalPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(
                newPhysicalPath,
                FileMode.CreateNew))
            {
                await request.Image.CopyToAsync(stream);
            }

            newImagePath = $"/images/profiles/{fileName}";
        }

        var dto = new ProfileUpdateDTO
        {
            UserName = request.UserName,
            PhoneNumber = request.PhoneNumber,
            Location = request.Location,
            ProfileImage = newImagePath
        };

        try
        {
            var result = await service.UpdateProfileAsync(userId, dto);

            if (!result)
            {
                if (newPhysicalPath != null)
                    System.IO.File.Delete(newPhysicalPath);

                return NotFound("User not found.");
            }

            // Delete old image only after successful database update
            if (newImagePath != oldProfile.ProfileImage &&
                !string.IsNullOrEmpty(oldProfile.ProfileImage))
            {
                var oldPhysicalPath = Path.Combine(
                    environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
                    oldProfile.ProfileImage.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar)
                );

                if (System.IO.File.Exists(oldPhysicalPath))
                    System.IO.File.Delete(oldPhysicalPath);
            }

            return Ok("Profile updated successfully.");
        }
        catch
        {
            if (newPhysicalPath != null &&
                System.IO.File.Exists(newPhysicalPath))
            {
                System.IO.File.Delete(newPhysicalPath);
            }

            throw;
        }
    }
}