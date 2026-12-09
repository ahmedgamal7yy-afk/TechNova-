namespace Malaz.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public int HospitalId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public Hospital Hospital { get; set; } = null!;
        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}
