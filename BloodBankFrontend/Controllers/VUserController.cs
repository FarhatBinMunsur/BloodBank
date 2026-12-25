using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class VUserController : Controller
    {

        private readonly HttpClient client;

        public VUserController(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");

            
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var url = "http://farhatblbapi.runasp.net/api/User/Register";

            if(model.Role=="Donor" && string.IsNullOrEmpty(model.BloodGroup))
            {
                ModelState.AddModelError("BloodGroup", "Bg Required for a donor.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await client.PostAsJsonAsync(
                url,
                new
                {
                    model.UserName,
                    model.Email,
                    model.Password,
                    model.PhoneNumber,
                    model.Role,
                    model.BloodGroup,
                    model.LastDonate,
                    model.Location,
                    model.IsAvailable
                }
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["regSuccess"] = "Registration successful!";
                return RedirectToAction("Login", "Login");
            }

            // Read the actual backend error
            string error = await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(model);
        }
    }
}
