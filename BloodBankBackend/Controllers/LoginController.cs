using BloodBankBackend.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BloodBankBackend.Models;
using BloodBankBackend.Models.Dto;


namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController(AppDbContext context) : ControllerBase
    {
        [HttpPost]
        public IActionResult Login(LoginDto user)
        {
            var Tuser = context.Users.FirstOrDefault(u=>u.Email==user.Email && u.Password==user.Password);
            if (Tuser == null) {

                
                return BadRequest();
            }


            HttpContext.Session.SetString("Email", Tuser.Email);
            HttpContext.Session.SetString("Role",Tuser.Role);

            return Ok(
                    new
                    {
                        Id=Tuser.Id,
                        UserName=Tuser.UserName,
                        Email = Tuser.Email,
                        Role = Tuser.Role,
                        BloodGroup=Tuser.BloodGroup
                    }
                );
        }

       


    }
}
