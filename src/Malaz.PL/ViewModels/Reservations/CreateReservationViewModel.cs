using Malaz.DAL.Entities;

namespace Malaz.PL.ViewModels.Reservations;

public class CreateReservationViewModel
{
    public string? DepartmentName { get; set; }
    public List<Bed> Beds { get; set; } = [];
}
