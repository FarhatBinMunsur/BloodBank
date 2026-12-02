using BloodBankBackend.EF;
using BloodBankBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(AppDbContext context): ControllerBase
    {

        [HttpGet("getAllAdmin")]
        public IActionResult GetAllAdmin()
        {
            var admins=context.Users.Where(u=>u.Role=="Admin").ToList();

            if (admins == null) { 
                return NotFound("No Admins Found");
            }

            return Ok(admins);
        }

        [HttpDelete("deleteadmin")]
        public IActionResult DeleteAdmin(Guid id)
        {
            var countadmin = context.Users.Where(a => a.Role == "Admin").Count();

            if (countadmin == 1) {
                return BadRequest("Must Have atleast one admin. Can't Delete. ");
            }

            var admin = context.Users.Find(id);
            if (admin == null) { 
                return NotFound();
            }
            context.Users.Remove(admin);
            context.SaveChanges();

            return Ok("Deleted");
        }

        [HttpGet("editadmin")]
        public IActionResult EditAdmin(Guid id) {
            var user = context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPatch("editadminPatch")]
        public IActionResult EditAdmin([FromBody] User user)
        {
            var admin = context.Users.Find(user.Id);

            if (admin == null)
            {
                return NotFound();
            }

            admin.UserName = user.UserName;
            admin.Email = user.Email;
            admin.PhoneNumber= user.PhoneNumber;
            admin.Location = user.Location; 

            context.SaveChanges();

            return Ok(admin);
        }

        [HttpGet("getalluser")]
        public IActionResult getAllUsers()
        {
            var users = context.Users.Where(u=>u.Role=="Donor" || u.Role=="Receiver").ToList();

            if (users == null)
            {
                return NotFound();

            }

            return Ok(users);
        }



    }
}
