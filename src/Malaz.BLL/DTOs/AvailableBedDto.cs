using Malaz.DAL.Enums;

namespace Malaz.BLL.DTOs
{
    public class AvailableBedDto
    {
        public int BedId { get; set; }
        public string BedCode { get; set; } = string.Empty;
        public BedType BedType { get; set; }
    }
}