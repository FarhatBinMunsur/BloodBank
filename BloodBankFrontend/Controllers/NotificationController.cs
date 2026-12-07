using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class NotificationController : Controller
    {
        private readonly HttpClient client;

        public NotificationController(IHttpClientFactory factory)
        {
            client = factory.CreateClient();

        }

        [HttpGet]
        public async Task<IActionResult> setRead(Guid id,string utype)
        {
            var url = $"http://localhost:5138/api/Notification/setRead?id={id}";

            var response=await client.PatchAsync(url,null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["error"]="Error";
            }

            return RedirectToAction("Notifications",controllerName:utype);

            //return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
