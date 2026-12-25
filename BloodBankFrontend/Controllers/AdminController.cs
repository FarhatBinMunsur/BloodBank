using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace BloodBankFrontend.Controllers
{
    [Authorize(Roles ="Admin")]
    public class AdminController : Controller
    {

        private readonly HttpClient client;

        public AdminController(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");
        }

        public IActionResult DashBoard()
        {
            var username = HttpContext.Session.GetString("UserName");
            TempData["un"]=username;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ManageUser(string? role)
        {
            if (string.IsNullOrEmpty(role))
            {
                role = "All";
            }

            var url = $"http://farhatblbapi.runasp.net/api/Admin/getalluser?role={role}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<UserViewModel>());
            }

            var users = await response.Content
                .ReadFromJsonAsync<List<UserViewModel>>();

            ViewBag.SelectedRole = role;

            return View(users ?? new List<UserViewModel>());
        }


        [HttpGet]
        public async Task<IActionResult> ManageAdmin()
        {
            var url = "http://farhatblbapi.runasp.net/api/Admin/getAllAdmin";

            var response=await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<UserViewModel>());
            }

            var admins=await response.Content.ReadFromJsonAsync<List<UserViewModel>>();
            return View(admins);
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateAdmin(RegisterViewModel admin)
        {
            var url = "http://farhatblbapi.runasp.net/api/User/register";

            if (!ModelState.IsValid)
            {
                return View(admin);
            }

            var response = await client.PostAsJsonAsync(url, new
            {
                admin.UserName,
                admin.Email,
                admin.Password,
                admin.PhoneNumber,
                admin.Role,         //hidden input
                admin.Location
            });

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Admin added successfully!";
                return Redirect("ManageAdmin");
            }

            string error = await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(admin);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var url = $"http://farhatblbapi.runasp.net/api/admin/editadmin?id={id}";

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var admin=await response.Content.ReadFromJsonAsync<RegisterViewModel>();
                return View(admin);
            }

            return RedirectToAction("ManageAdmin");
        }

        [HttpPost]

        public async Task<IActionResult> Edit(RegisterViewModel user)
        {
            var url = $"http://farhatblbapi.runasp.net/api/admin/editadminPatch";

            var response = await client.PatchAsJsonAsync(url, user);
            var result = await response.Content.ReadAsStringAsync();

            Console.WriteLine("STATUS: " + response.StatusCode);
            Console.WriteLine("ERROR: " + result);

            if (response.IsSuccessStatusCode) {
                return RedirectToAction("ManageAdmin");
            }
            var error = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(user);

        }

        [HttpGet]
        public  async Task<IActionResult> Delete(Guid did,string page)
        {
            var url = $"http://farhatblbapi.runasp.net/api/admin/deleteadmin?id={did}";

            var response = await client.DeleteAsync(url);

            if (response.IsSuccessStatusCode) {

                TempData["Success"] = "Deleted successfully!";
                return Redirect(page);
            }

            var error = await response.Content.ReadAsStringAsync();
            //if(error!=null) TempData["Error"]= "Unsuccessful";
            TempData["Error"]=error;
            return Redirect(page);

        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetString("Id");

            if (!Guid.TryParse(userId, out Guid id))
            {
                return RedirectToAction("Login", "Login");
            }

            var response = await client.GetAsync($"http://farhatblbapi.runasp.net/api/Admin/Dashboard?id={id}");

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login", "Login");
            }

            var data = await response.Content.ReadFromJsonAsync<AdminDashboardViewModel>();

            if (data == null)
            {
                return View("Error");
            }

            return View(data);
        }


    }
}
