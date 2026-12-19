using BloodBank.BLL.Services;
using BloodBank.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class AdminController(IAdminService service) : ControllerBase
    {
        [HttpGet("getAllAdmin")]
        public async Task<IActionResult> GetAllAdmin()
        {
            var admins = await service.GetAdminsAsync();

            if (admins.Count == 0)
            {
                return NotFound("No Admins Found");
            }

            return Ok(admins);
        }

        [HttpDelete("deleteadmin")]
        public async Task<IActionResult> DeleteAdmin(Guid id)
        {
            var result = await service.DeleteAsync(id);

            if (result.Error != null)
            {
                return BadRequest(result.Error);
            }

            if (!result.Success)
            {
                return NotFound();
            }

            return Ok("Deleted");
        }

        [HttpGet("editadmin")]
        public async Task<IActionResult> EditAdmin(Guid id)
        {
            var user = await service.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound("Admin not found");
            }

            return Ok(user);
        }

        [HttpPatch("editadminPatch")]
        public async Task<IActionResult> EditAdmin([FromBody] User user)
        {
            var updated = await service.UpdateAsync(user);

            if (!updated)
            {
                
                return BadRequest("Admin not found");
            }

            var admin = await service.GetByIdAsync(user.Id);

            return Ok(admin);
        }

        [HttpGet("getalluser")]
        public async Task<IActionResult> GetAllUsers(string? role)
        {
            var users = await service.GetNonAdminsAsync(role);

            return Ok(users);
        }

        [HttpGet("Dashboard")]
        
        public async Task<IActionResult> Dashboard(Guid id)
        {
            var result = await service.GetDashboardAsync(id);

            if (result == null)
            {
                return NotFound("Admin not found.");
            }

            return Ok(result);
        }
    }
}
