using System.ComponentModel.DataAnnotations;
using Malaz.BLL.DTOs;
using Malaz.DAL.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.ViewModels.Beds;

public class SearchBedsViewModel
{
    [Display(Name = "Department")]
    public string? SelectedDepartment { get; set; }

    [Display(Name = "Hospital Type")]
    public int? HospitalTypeId { get; set; }

    [Display(Name = "Bed Type")]
    public BedType? BedType { get; set; }

    [Range(-90.0, 90.0)]
    public double UserLat { get; set; } = 30.5595;

    [Range(-180.0, 180.0)]
    public double UserLng { get; set; } = 31.0118;

    public List<SelectListItem> Departments { get; set; } = [];
    public List<SelectListItem> HospitalTypes { get; set; } = [];

    public bool HasSearched { get; set; }
    public List<AvailableHospitalDto> Results { get; set; } = [];
}