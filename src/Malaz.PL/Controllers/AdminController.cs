using Malaz.DAL.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Malaz.PL.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}