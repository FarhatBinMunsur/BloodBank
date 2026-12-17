using BloodBank.BLL.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BloodBank.BLL.Services;

namespace BloodBankBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly IConfiguration _configuration;

        public LoginController(
            IAuthenticationService authService,
            IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto user)
        {
            var authUser = await _authService.LoginAsync(
                user.Email,
                user.Password
            );

            if (authUser == null)
            {
                return Unauthorized("Invalid Email or Password");
            }

            var jwtSettings = _configuration.GetSection("Jwt");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, authUser.Id.ToString()),
                new Claim(ClaimTypes.Name, authUser.UserName),
                new Claim(ClaimTypes.Email, authUser.Email),
                new Claim(ClaimTypes.Role, authUser.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(jwtSettings["ExpiryMinutes"])
                ),
                signingCredentials: credentials
            );

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                Token = jwtToken,
                Id = authUser.Id,
                UserName = authUser.UserName,
                Email = authUser.Email,
                Role = authUser.Role,
                BloodGroup = authUser.BloodGroup
            });
        }
    }
}
