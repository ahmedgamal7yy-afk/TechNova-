using Malaz.DAL.Enums;

namespace Malaz.DAL.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BedId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? ConfirmedByUserId { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.PendingReception;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }

        public Bed Bed { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public ApplicationUser? ConfirmedByUser { get; set; }
    }
}