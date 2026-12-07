using BloodBankBackend.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BloodBankBackend.Models;
using BloodBankBackend.Models.Dto;
using AutoMapper;


namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController(AppDbContext context,IMapper mapper) : ControllerBase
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

            //return Ok(
            //        new
            //        {
            //            Id=Tuser.Id,
            //            UserName=Tuser.UserName,
            //            Email = Tuser.Email,
            //            Role = Tuser.Role,
            //            BloodGroup=Tuser.BloodGroup
            //        }
            //    );

            var response = mapper.Map<LoginResponseDto>(Tuser);

            return Ok(response);
        }

       


    }
}
