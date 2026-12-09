
using Malaz.DAL.Entities;

namespace Malaz.BLL.Services.Interfaces;

public interface IReservationService
{
    Task<Reservation> CreateReservationAsync(
        int bedId,
        string userId,
        double userLat,
        double userLng);

    Task<bool> CancelReservationAsync(
        int reservationId,
        string userId);

    Task<List<Reservation>> GetMyReservationsAsync(string userId);

    Task<int> ExpirePendingReservationsAsync();
}
