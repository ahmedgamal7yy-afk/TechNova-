using Malaz.BLL.Services;
using Malaz.DAL.Context;
using Malaz.DAL.Enums;
using Malaz.PL.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Malaz.PL.Controllers
{
    public class HomeController : Controller
    {
        
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["ContactSuccess"] = "Thank you for contacting Malaz. Our support team has received your message and will get back to you shortly.";
            return RedirectToAction(nameof(Contact));
        }


    }
}
