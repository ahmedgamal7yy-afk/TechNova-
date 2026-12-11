using System.ComponentModel.DataAnnotations;

namespace Malaz.PL.ViewModels.Admin;

public class HospitalTypeFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    [Display(Name = "Type name")]
    public string Name { get; set; } = string.Empty;
}