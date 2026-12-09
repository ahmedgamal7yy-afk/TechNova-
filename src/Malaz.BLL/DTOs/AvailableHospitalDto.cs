namespace Malaz.BLL.DTOs
{
    public class AvailableHospitalDto
    {
        public int HospitalId { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string HospitalTypeName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int AvailableBedsCount { get; set; }
        public double DistanceKm { get; set; }
        public int EstimatedArrivalMinutes { get; set; }
    }
}