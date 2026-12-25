using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;
namespace BloodBankFrontend.Controllers
{
    public class NotificationController : Controller
    {
        private readonly HttpClient client;

        public NotificationController(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");

        }

        [HttpGet]
        public async Task<IActionResult> setRead(Guid id,string utype)
        {
            var url = $"http://farhatblbapi.runasp.net/api/Notification/setRead?id={id}";

            var response=await client.PatchAsync(url,null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["error"]="Error";
            }

            return RedirectToAction("Notifications",controllerName:utype);

            //return View();
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.UnreadCount = await GetUnreadCountAsync();

            return View();
        }

        private async Task<int> GetUnreadCountAsync()
        {
            var id = HttpContext.Session.GetString("Id");

            var url = $"http://farhatblbapi.runasp.net/api/Notification/UnreadCount?id={id}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return 0;

            return await response.Content.ReadFromJsonAsync<int>();
        }
    }
}
