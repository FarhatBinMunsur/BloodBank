using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class ProfileController : Controller
    {
        private readonly HttpClient client;

        public ProfileController(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");
        }

        // GET: Account/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var response = await client.GetAsync("http://farhatblbapi.runasp.net/api/Profile");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to load profile.";
                return RedirectToAction("Login", "Login");
            }

            var model = await response.Content
                .ReadFromJsonAsync<ProfileViewModel>();

            if (model == null)
                return NotFound();

            if (!string.IsNullOrEmpty(model.ProfileImage))
            {
                model.ProfileImage =
                    "http://farhatblbapi.runasp.net" + model.ProfileImage;
            }

            return View(model);
        }

        // GET: Account/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var response = await client.GetAsync("http://farhatblbapi.runasp.net/api/Profile");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var model = await response.Content
                .ReadFromJsonAsync<ProfileViewModel>();

            if (model == null)
                return NotFound();

            if (!string.IsNullOrEmpty(model.ProfileImage))
            {
                model.ProfileImage =
                    "http://farhatblbapi.runasp.net" + model.ProfileImage;
            }

            return View(model);
        }

        // POST: Account/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            ProfileViewModel model)
        {
            ModelState.Remove(nameof(model.Email));
            ModelState.Remove(nameof(model.Role));
            ModelState.Remove(nameof(model.BloodGroup));

            if (!ModelState.IsValid)
                return View(model);

            using var content = new MultipartFormDataContent();

            content.Add(
                new StringContent(model.UserName),
                nameof(model.UserName)
            );

            content.Add(
                new StringContent(model.PhoneNumber),
                nameof(model.PhoneNumber)
            );

            content.Add(
                new StringContent(model.Location),
                nameof(model.Location)
            );

            if (model.Image != null && model.Image.Length > 0)
            {
                var imageContent = new StreamContent(model.Image.OpenReadStream());

                imageContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(
                        model.Image.ContentType
                    );

                content.Add(
                    imageContent,
                    "Image",
                    model.Image.FileName
                );
            }

            var response = await client.PutAsync(
                "http://farhatblbapi.runasp.net/api/Profile/Update",
                content
            );

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction(nameof(Profile));
        }
    }
}
