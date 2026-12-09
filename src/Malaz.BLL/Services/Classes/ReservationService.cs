
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Entities;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IBedRepository _bedRepo;
    private readonly IAvailabilityService _availabilityService;

    public ReservationService(
        IReservationRepository reservationRepo,
        IBedRepository bedRepo,
        IAvailabilityService availabilityService)
    {
        _reservationRepo = reservationRepo;
        _bedRepo = bedRepo;
        _availabilityService = availabilityService;
    }

    // Create a new reservation
    public async Task<Reservation> CreateReservationAsync(
        int bedId,
        string userId,
        double userLat,
        double userLng)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required.");

        var bed = await _bedRepo.Query()
            .Include(b => b.Department)
                .ThenInclude(d => d.Hospital)
            .FirstOrDefaultAsync(b => b.Id == bedId);

        if (bed == null)
            throw new InvalidOperationException("Bed not found.");

        if (!bed.Department.IsActive || !bed.Department.Hospital.IsActive)
            throw new InvalidOperationException(
                "Hospital or department is inactive.");

        if (bed.Status != BedStatus.Available)
            throw new InvalidOperationException(
                "This bed is not available.");

        int? estimatedMinutes =
            await _availabilityService.GetEstimatedArrivalMinutesAsync(
                bed.Department.HospitalId,
                userLat,
                userLng);

        if (estimatedMinutes == null)
            throw new InvalidOperationException(
                "The hospital is outside the allowed arrival time.");

        var now = DateTime.UtcNow;

        var reservation = new Reservation
        {
            BedId = bed.Id,
            UserId = userId,
            Status = ReservationStatus.PendingReception,
            CreatedAt = now,

            // Estimated travel time + 10 minutes grace period
            ExpiresAt = now.AddMinutes(estimatedMinutes.Value + 10)
        };

        bed.Status = BedStatus.Reserved;

        _bedRepo.Update(bed);
        _reservationRepo.Add(reservation);

        try
        {
            await _reservationRepo.SaveAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException(
                "This bed was reserved by another patient. Please search again.");
        }

        return reservation;
    }

    // Cancel a patient's reservation
    public async Task<bool> CancelReservationAsync(
        int reservationId,
        string userId)
    {
        var reservation = await _reservationRepo.Query()
            .Include(r => r.Bed)
            .FirstOrDefaultAsync(r =>
                r.Id == reservationId &&
                r.UserId == userId);

        if (reservation == null)
            return false;

        if (reservation.Status != ReservationStatus.PendingReception)
            return false;

        reservation.Status = ReservationStatus.Cancelled;
        reservation.Bed.Status = BedStatus.Available;

        _reservationRepo.Update(reservation);
        _bedRepo.Update(reservation.Bed);

        await _reservationRepo.SaveAsync();

        return true;
    }

    // Get all reservations for the current patient
    public async Task<List<Reservation>> GetMyReservationsAsync(
        string userId)
    {
        return await _reservationRepo.GetByUserIdAsync(userId);
    }

    // Expire reservations whose expiration time has passed
    public async Task<int> ExpirePendingReservationsAsync()
    {
        var now = DateTime.UtcNow;

        var expiredReservations = await _reservationRepo.Query()
            .Include(r => r.Bed)
            .Where(r =>
                r.Status == ReservationStatus.PendingReception &&
                r.ExpiresAt <= now)
            .ToListAsync();

        foreach (var reservation in expiredReservations)
        {
            reservation.Status = ReservationStatus.Expired;

            if (reservation.Bed != null &&
                reservation.Bed.Status == BedStatus.Reserved)
            {
                reservation.Bed.Status = BedStatus.Available;
                _bedRepo.Update(reservation.Bed);
            }

            _reservationRepo.Update(reservation);
        }

        if (expiredReservations.Count > 0)
        {
            await _reservationRepo.SaveAsync();
        }

        return expiredReservations.Count;
    }
}
