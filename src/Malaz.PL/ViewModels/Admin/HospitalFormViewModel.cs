using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.ViewModels.Admin;

public class HospitalFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
    [Display(Name = "Hospital name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
    public string Address { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a hospital type.")]
    [Display(Name = "Hospital type")]
    public int HospitalTypeId { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double Longitude { get; set; }

    [Range(1, 600, ErrorMessage = "Max arrival minutes must be between 1 and 600.")]
    [Display(Name = "Max arrival minutes")]
    public int MaxArrivalMinutes { get; set; } = 15;

    public List<SelectListItem> Types { get; set; } = new();
}