using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BloodBankFrontend.Controllers
{
    [Authorize(Roles ="Donor")]
    public class DonorController : Controller
    {
        private readonly HttpClient client;

        public DonorController(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");

        }

        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        //public IActionResult Dashboard()
        //{
        //    ViewBag.Id= HttpContext.Session.GetString("Id");
        //    ViewBag.userName = HttpContext.Session.GetString("UserName");
        //    ViewBag.email = HttpContext.Session.GetString("Email");
        //    ViewBag.bg= HttpContext.Session.GetString("BloodGroup");


        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> DonorsBloodRequests()
        {
            var donorID = HttpContext.Session.GetString("Id");

            var url = $"http://farhatblbapi.runasp.net/api/Donor/ReceivedRequsts?id={donorID}";

            var response= await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                TempData["noData"]="No Requests";
                return View(new List<ReadReceivedRequestViewModel>());

            }

            var result= await response.Content.ReadFromJsonAsync<List<ReadReceivedRequestViewModel>>();


            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> AcceptRequest(Guid id,Guid senderId,Guid ReceiverId)
        {
            var url = $"http://farhatblbapi.runasp.net/api/Donor/AcceptRequest?id={id}";



            //var response=await client.PutAsync(url,null);

            //if (!response.IsSuccessStatusCode) {
            //    TempData["Error"] = "Cant Accept";
            //}

            var response = await client.PutAsync(url, null);

            var message = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = $"Status: {response.StatusCode}, Message: {message}";

                return RedirectToAction("DonorsBloodRequests");
            }



            var notificationUrl = $"http://farhatblbapi.runasp.net/api/Notification/CreateNotification?Reqid={id}&SenderId={senderId}&ReceiverId={ReceiverId}";

            var nresponse = await client.PostAsync(notificationUrl,null);

            if (!nresponse.IsSuccessStatusCode)
            {
                TempData["Error"] = "notification could not be created.";

            }


            return RedirectToAction("DonorsBloodRequests");


        }

        [HttpGet]
        public async Task<IActionResult> RejectRequest(Guid id, Guid senderId, Guid ReceiverId)
        {
            var url = $"http://farhatblbapi.runasp.net/api/Donor/RejectRequest?id={id}";

            var response = await client.PutAsync(url,null);

            if (!response.IsSuccessStatusCode)
            {
                //TempData["Error"] = "Cant Accept";
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = $"Error: {response.StatusCode} - {error}";

            }

            var notificationUrl = $"http://farhatblbapi.runasp.net/api/Notification/CreateNotification?Reqid={id}&SenderId={senderId}&ReceiverId={ReceiverId}";

            var nresponse = await client.PostAsync(notificationUrl, null);

            if (!nresponse.IsSuccessStatusCode)
            {
                TempData["Error"] = "notification could not be created.";

            }

            return RedirectToAction("DonorsBloodRequests");


        }

        [HttpPost]
        public async Task<IActionResult> SetIsReady(bool isReady)
        {
            var id = HttpContext.Session.GetString("Id");

            var url = $"http://farhatblbapi.runasp.net/api/Donor/SetIsReady?id={id}&isReady={isReady}";

            var response = await client.PutAsync(url, null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Availability Updated";
            }
            else
            {
                TempData["Error"] = "Update Failed";
            }

            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            var id = HttpContext.Session.GetString("Id");
            var url = $"http://farhatblbapi.runasp.net/api/Notification/ReadNotification?id={id}";
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                //return Content("API request failed: " + response.StatusCode);

                TempData["noData"] = "nodata";
                return View(new List<NotificationViewModel>());
            }

            var notifications = await response.Content.ReadFromJsonAsync<List<NotificationViewModel>>();


            if (notifications == null)
            {
                return Content("Deserialization returned null");
            }

            //return Content("Notification count: " + notifications.Count);

            

            return View(notifications);
        }


        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var id = HttpContext.Session.GetString("Id");

            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Login", "Login");
            }

            var url = $"http://farhatblbapi.runasp.net/api/Donor/Dashboard?id={id}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to load dashboard.";
                return View();
            }

            var dashboard = await response.Content
                .ReadFromJsonAsync<DonorDashboardViewModel>();

            return View(dashboard);
        }


        public async Task<IActionResult> DonationHistory()
        {
            var donorId = HttpContext.Session.GetString("Id");

            if (string.IsNullOrEmpty(donorId))
            {
                return RedirectToAction("Login", "Login");
            }

            var url = $"api/Donor/DonationHistory?id={donorId}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to load donation history.";
                return View(new DonationHistoryViewModel());
            }

            var result = await response.Content
                .ReadFromJsonAsync<DonationHistoryViewModel>();

            return View(result ?? new DonationHistoryViewModel());
        }
    }
}
