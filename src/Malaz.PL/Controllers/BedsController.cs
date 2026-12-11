using Malaz.BLL.Services.Interfaces;
using Malaz.PL.ViewModels.Beds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers;

[Authorize]
public class BedsController : Controller
{
    private readonly IAvailabilityService _availabilityService;

    public BedsController(IAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(SearchBedsViewModel? model)
    {
        model ??= new SearchBedsViewModel();

        await PopulateDropdownsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.SelectedDepartment))
        {
            model.Results = await _availabilityService.SearchAvailableHospitalsByDepartmentNameAsync(
                model.SelectedDepartment,
                model.BedType,
                model.UserLat,
                model.UserLng,
                model.HospitalTypeId);

            model.HasSearched = true;
        }

        return View(model);
    }

    private async Task PopulateDropdownsAsync(SearchBedsViewModel model)
    {
        var departments = await _availabilityService.GetDepartmentsAsync();
        model.Departments = departments
            .Select(d => new SelectListItem(d.Name, d.Name))
            .ToList();

        var hospitalTypes = await _availabilityService.GetHospitalTypesAsync();
        model.HospitalTypes = hospitalTypes
            .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
            .ToList();
    }
}