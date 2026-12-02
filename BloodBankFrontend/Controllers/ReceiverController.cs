using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class ReceiverController: Controller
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

            var response =await client .GetAsync(url);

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

            var response = await client .GetAsync(url);

            //var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode) {
                //return Content(result);
                return RedirectToAction("FindDonors");
            }

            var donor=await response.Content.ReadFromJsonAsync<UserViewModel>();

            return View(donor);
        }


        [HttpPost]
        public async Task<IActionResult> SendDonationRequest(CreateBloodRequestViewModel request)
        {
            // Get receiver ID from Session,who is  looged in right now
            var receiverId = HttpContext.Session.GetString("Id");

            if (string.IsNullOrEmpty(receiverId))
            {
                return RedirectToAction("Login", "Login");
            }

            var data = new
            {
                ReceiverId = Guid.Parse(receiverId),
                DonorId = request.DonorId,
                BloodGroup = request.BloodGroup,
                Quantity = request.Quantity,
                HospitalName = request.HospitalName,
                HospitalLocation = request.HospitalLocation,
                RequiredDate = request.RequiredDate,
                ContactNumber = request.ContactNumber,
                AdditionalInformation = request.AdditionalInformation
            };

            var url = "http://localhost:5138/api/BloodRequests/CreateRequest";

            var response = await client.PostAsJsonAsync(url, data);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Blood request sent successfully!";

                return RedirectToAction("MyRequests");
            }

            var error = await response.Content.ReadAsStringAsync();

            return Content(error);
        }

        [HttpGet]
        public async Task<IActionResult> MyRequests()
        {
            var receiverId = HttpContext.Session.GetString("Id");

            var url = $"http://localhost:5138/api/Receiver/MyRequest?id={receiverId}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode) {
                TempData["noData"] = "No request found";
            }

            var myrequests=await response.Content.ReadFromJsonAsync<List<ReadBloodRequestViewModel>>();

            return View(myrequests);

        }

        [HttpGet]

        public async Task<IActionResult> CancelRequest(Guid id) {

            var url = $"http://localhost:5138/api/BloodRequests/CancelRequest?id={id}";

            var response =await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                TempData["Deleted"]="Deleted Successfully";
            }


            return RedirectToAction("MyRequests");

        }

    }
}
