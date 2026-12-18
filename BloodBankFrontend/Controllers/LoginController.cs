
using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Net.Http.Json;

namespace BloodBankFrontend.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel user)
        {
            var client = _httpClientFactory.CreateClient("BloodBankApi");

            var response = await client.PostAsJsonAsync(
                "api/login",
                user
            );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.LoginError = "Invalid Email or Password";
                return View(user);
            }

            var loggedInUser = await response.Content
                .ReadFromJsonAsync<UserViewModel>();

            if (loggedInUser == null ||
                string.IsNullOrEmpty(loggedInUser.Token))
            {
                ViewBag.LoginError = "Invalid login response";
                return View(user);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, loggedInUser.Id.ToString()),
                new Claim(ClaimTypes.Name, loggedInUser.UserName),
                new Claim(ClaimTypes.Email, loggedInUser.Email),
                new Claim(ClaimTypes.Role, loggedInUser.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
            };

            properties.StoreTokens(new List<AuthenticationToken>
            {
                new AuthenticationToken
                {
                    Name = "access_token",
                    Value = loggedInUser.Token
                }
            });

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties
            );

            // Store user information in Session for Sidebar
            HttpContext.Session.SetString("Role", loggedInUser.Role);
            HttpContext.Session.SetString("UserName", loggedInUser.UserName);
            HttpContext.Session.SetString("Email", loggedInUser.Email);
            HttpContext.Session.SetString("Id",loggedInUser.Id.ToString());

            if (loggedInUser.Role == "Admin")
                return RedirectToAction("DashBoard", "Admin");

            if (loggedInUser.Role == "Donor")
                return RedirectToAction("Dashboard", "Donor");

            if (loggedInUser.Role == "Receiver")
                return RedirectToAction("Dashboard", "Receiver");

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return Forbid();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            string role = HttpContext.Session.GetString("Role");

            return View("AccessDenied",role);
        }
    }
}
