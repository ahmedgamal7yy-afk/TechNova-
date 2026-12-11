using Malaz.DAL.Enums;
using System.Data;

namespace Malaz.DAL.Entities
{
    public class Bed
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string BedCode { get; set; } = string.Empty;
        public BedType BedType { get; set; }
        public BedStatus Status { get; set; } = BedStatus.Available;
        public byte[] RowVersion { get; set; } = null!;

        public Department Department { get; set; } = null!;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}