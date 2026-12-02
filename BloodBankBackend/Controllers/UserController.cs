using BloodBankBackend.EF;
using BloodBankBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(AppDbContext context) : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Registration(User user)
        {
            var Tuser = context.Users.FirstOrDefault(u => u.Email == user.Email);
            if (Tuser != null)
            {
                ModelState.AddModelError("Email", "User Already Exists");
                return BadRequest("User Already Exists.");
            }

            user.Id=Guid.NewGuid();
            context.Users.Add(user);
            context.SaveChanges();

            return Ok("Registration Successful.");

        }
    }
}
