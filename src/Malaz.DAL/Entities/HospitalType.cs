namespace Malaz.DAL.Entities
{
    public class HospitalType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Hospital> Hospitals { get; set; } = new List<Hospital>();
    }
}
