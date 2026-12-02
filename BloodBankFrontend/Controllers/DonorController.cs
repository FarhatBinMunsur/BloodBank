using BloodBankFrontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankFrontend.Controllers
{
    public class DonorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            ViewBag.Id= HttpContext.Session.GetString("Id");
            ViewBag.userName = HttpContext.Session.GetString("UserName");
            ViewBag.email = HttpContext.Session.GetString("Email");
            ViewBag.bg= HttpContext.Session.GetString("BloodGroup");


            return View();
        }
    }
}
