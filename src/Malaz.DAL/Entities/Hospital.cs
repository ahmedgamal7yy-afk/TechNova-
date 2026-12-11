namespace Malaz.DAL.Entities
{
    public class Hospital
    {
        public int Id { get; set; }
        public int HospitalTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int MaxArrivalMinutes { get; set; } = 15;
        public bool IsActive { get; set; } = true;

        public HospitalType HospitalType { get; set; } = null!;
        public ICollection<Department> Departments { get; set; } = new List<Department>();
        public ICollection<ApplicationUser> Receptionists { get; set; } = new List<ApplicationUser>();
    }
}