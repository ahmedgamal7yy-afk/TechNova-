using Microsoft.AspNetCore.Mvc;

public class ReceptionController : Controller
{
    public IActionResult Index()
    {
        return Content("Reception Dashboard is working!");
    }

    public IActionResult Bookings()
    {
        return View();
    }
    public IActionResult ConfirmArrival(int id)
{
    return Content("Arrival confirmed for booking: " + id);
}
public IActionResult DischargePatient(int id)
{
    return Content("Patient discharged for booking: " + id);
}
public IActionResult ExpiredBookings()
{
    return Content("Expired bookings page");
}
}