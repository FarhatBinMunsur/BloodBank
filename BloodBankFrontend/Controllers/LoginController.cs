using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;
//using System.Net.Http.Json;
//using System.Net.Http;
//using System.Threading.Tasks;

namespace BloodBankFrontend.Controllers
{
    public class LoginController : Controller
    {
        private readonly HttpClient _httpClient;

        public LoginController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel user)
        {
            var url = "http://localhost:5138/api/login";
            
            var response = await _httpClient.PostAsJsonAsync(url,user);

            if (response.IsSuccessStatusCode)
            {
                var loggedInUser = await response.Content.ReadFromJsonAsync<UserViewModel>();

                HttpContext.Session.SetString("Id", loggedInUser.Id.ToString());
                HttpContext.Session.SetString("UserName", loggedInUser.UserName);
                HttpContext.Session.SetString("Email", loggedInUser.Email);
                HttpContext.Session.SetString("Role", loggedInUser.Role);
                HttpContext.Session.SetString("BloodGroup", loggedInUser.BloodGroup?? "");

                

                if (loggedInUser.Role == "Admin")
                {
                    return RedirectToAction("Index", "Home");

                }

                else if(loggedInUser.Role == "Donor")
                {
                    return RedirectToAction("Dashboard", "Donor");
                }

                else
                {
                    return RedirectToAction("Dashboard", "Receiver");
                }
            }


            ViewBag.LoginError = "Invalid Email or Password";

            return View(user);
        }
    }
}
