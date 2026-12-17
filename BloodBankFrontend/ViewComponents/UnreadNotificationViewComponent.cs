
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;

namespace BloodBankFrontend.ViewComponents
{
    public class UnreadNotificationViewComponent : ViewComponent
    {
        private readonly HttpClient client;

        public UnreadNotificationViewComponent(IHttpClientFactory factory)
        {
            client = factory.CreateClient("BloodBankApi");
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var id = HttpContext.Session.GetString("Id");

            if (!Guid.TryParse(id, out Guid userId))
            {
                return Content("");
            }

            var url = $"api/Notification/UnreadCount?id={userId}";

            try
            {
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return Content("");
                }

                var count = await response.Content.ReadFromJsonAsync<int>();

                return View(count);
            }
            catch
            {
                return Content("");
            }
        }
    }
}
