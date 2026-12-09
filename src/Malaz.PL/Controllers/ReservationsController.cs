
using Malaz.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Malaz.PL.Controllers
{
    [Authorize(Roles = "Patient")]
    public class ReservationsController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(
            IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET: Reservations
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var reservations =
                await _reservationService.GetMyReservationsAsync(userId);

            return View(reservations);
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int bedId,
            double userLat,
            double userLng)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                await _reservationService.CreateReservationAsync(
                    bedId,
                    userId,
                    userLat,
                    userLng);

                TempData["Success"] =
                    "Reservation created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Beds");
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Beds");
            }
        }

        // POST: Reservations/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var cancelled =
                await _reservationService.CancelReservationAsync(
                    id, userId);

            if (cancelled)
            {
                TempData["Success"] =
                    "Reservation cancelled successfully.";
            }
            else
            {
                TempData["Error"] =
                    "Reservation could not be cancelled.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
