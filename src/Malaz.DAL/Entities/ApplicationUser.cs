using Microsoft.AspNetCore.Identity;

namespace Malaz.DAL.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public int? HospitalId { get; set; }
    public bool IsActive { get; set; } = true;

    public Hospital? Hospital { get; set; }
    public ICollection<Reservation> RequestedReservations { get; set; } = new List<Reservation>();
    public ICollection<Reservation> ConfirmedReservations { get; set; } = new List<Reservation>();
}