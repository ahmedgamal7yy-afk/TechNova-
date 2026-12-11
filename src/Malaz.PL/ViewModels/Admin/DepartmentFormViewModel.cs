using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.ViewModels.Admin;

public class DepartmentFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a hospital.")]
    [Display(Name = "Hospital")]
    public int HospitalId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(120, ErrorMessage = "Name cannot exceed 120 characters.")]
    [Display(Name = "Department name")]
    public string Name { get; set; } = string.Empty;

    public string HospitalName { get; set; } = string.Empty;

    public List<SelectListItem> Hospitals { get; set; } = new();
}