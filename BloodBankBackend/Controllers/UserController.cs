
using BloodBank.BLL.Services;
using BloodBank.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService service) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Registration([FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await service.RegisterAsync(user);

            if (!result)
            {
                return BadRequest("User Already Exists.");
            }

            return Ok("Registration Successful.");
        }
    }
}
