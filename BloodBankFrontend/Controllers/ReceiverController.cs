using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class ReceiverController : Controller
    {

        private readonly HttpClient client;

        public ReceiverController(IHttpClientFactory factory)
        {
            client = factory.CreateClient();

        }

        public IActionResult DashBoard()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> FindDonors()
        {
            var url = "http://localhost:5138/api/Receiver/getdonors";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                //No Donors
                TempData["NoDonor"] = "No Donors Found";
                return View(new List<UserViewModel>());
            }

            var donors = await response.Content.ReadFromJsonAsync<List<UserViewModel>>();

            return View(donors);
        }

        [HttpGet]
        public async Task<IActionResult> DonorDetails(Guid id)
        {
            var url = $"http://localhost:5138/api/Receiver/GetDetailsOfDonor?id={id}";

            var response = await client.GetAsync(url);

            //var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode) {
                //return Content(result);
                return RedirectToAction("FindDonors");
            }

            var donor = await response.Content.ReadFromJsonAsync<UserViewModel>();

            var model = new DonorDetailsViewModel
            {
                Donor = donor,
                Request = new CreateBloodRequestViewModel
                {
                    DonorId = donor.Id,
                    BloodGroup = donor.BloodGroup
                }
            };
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> SendDonationRequest(DonorDetailsViewModel model)
        {

            if (!ModelState.IsValid) {

                //var donor = await client.GetFromJsonAsync<UserViewModel>($"http://localhost:5138/api/Receiver/GetDetailsOfDonor?id={model.Request.DonorId}");
                ////return View("DonorDetails", donor);

                //model.Donor = donor;

                //return View("DonorDetails", model);


                //TEMPORA

                var errors = ModelState
      .Where(x => x.Value.Errors.Count > 0)
      .Select(x => new
      {
          Field = x.Key,
          Errors = x.Value.Errors.Select(e => e.ErrorMessage)
      })
      .ToList();

                var donor = await client.GetFromJsonAsync<UserViewModel>(
                    $"http://localhost:5138/api/Receiver/GetDetailsOfDonor?id={model.Request.DonorId}");

                model.Donor = donor;

                ViewBag.Errors = errors;

                return View("DonorDetails", model);

            }


            // Get receiver ID from Session,who is  looged in right now
            var receiverIdString = HttpContext.Session.GetString("Id");

            if (string.IsNullOrEmpty(receiverIdString))
            {
                return RedirectToAction("Login", "Login");
            }

            var receiverId = Guid.Parse(receiverIdString);

            var data = new
            {
                ReceiverId = receiverId,
                DonorId = model.Request.DonorId,
                BloodGroup = model.Request.BloodGroup,
                Quantity = model.Request.Quantity,
                HospitalName = model.Request.HospitalName,
                HospitalLocation = model.Request.HospitalLocation,
                RequiredDate = model.Request.RequiredDate,
                ContactNumber = model.Request.ContactNumber,
                AdditionalInformation = model.Request.AdditionalInformation
            };

            var url = "http://localhost:5138/api/BloodRequests/CreateRequest";

            var response = await client.PostAsJsonAsync(url, data);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return Content("Status: " + response.StatusCode + " Error: " + error);
            }

            //var error = await response.Content.ReadAsStringAsync();

            //return Content(error);

            var requestId = await response.Content.ReadFromJsonAsync<Guid>();

            var donorId = model.Request.DonorId;

            this.SendNotification(requestId, receiverId, donorId);
            return RedirectToAction("MyRequests");
        }

        [HttpGet]
        public async Task<IActionResult> MyRequests()
        {
            var receiverId = HttpContext.Session.GetString("Id");

            var url = $"http://localhost:5138/api/Receiver/MyRequest?id={receiverId}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode) {
                ViewData["error"] = "No request found";
                return View(new List<ReadBloodRequestViewModel>());
            }

            var myrequests = await response.Content.ReadFromJsonAsync<List<ReadBloodRequestViewModel>>();

            return View(myrequests);

        }

        [HttpGet]

        public async Task<IActionResult> CancelRequest(Guid id) {

            var url = $"http://localhost:5138/api/BloodRequests/CancelRequest?id={id}";

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                ViewData["error"] = "Cancelled Successfully";
            }


            return RedirectToAction("MyRequests");

        }


        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            var id = HttpContext.Session.GetString("Id");
            var url = $"http://localhost:5138/api/Notification/ReadNotification?id={id}";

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
                return Content("null");
            }

            //return Content("Notification count: " + notifications.Count);

            return View(notifications);
        }

        public async Task SendNotification(Guid reqId, Guid senderId, Guid receiverId)
        {
            var notificationUrl = $"http://localhost:5138/api/Notification/CreateNotification?Reqid={reqId}&SenderId={senderId}&ReceiverId={receiverId}";

            var nresponse = await client.PostAsync(notificationUrl, null);

            if (!nresponse.IsSuccessStatusCode)
            {
                TempData["Error"] = "notification could not be created.";

            }

        }

        [HttpPost]
        public async Task<IActionResult> FilterBg(string BgValue)
        {
            var url = $"http://localhost:5138/api/Receiver/FilterBg?BgValue={Uri.EscapeDataString(BgValue)}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                TempData["NoDonor"] = "No Donors Found";
                return View("FindDonors", new List<UserViewModel>());
            }

            var donors = await response.Content.ReadFromJsonAsync<List<UserViewModel>>();

            return View("FindDonors", donors);
        }

    }
}
