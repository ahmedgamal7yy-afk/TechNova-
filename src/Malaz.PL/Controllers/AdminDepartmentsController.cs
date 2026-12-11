using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.PL.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Departments")]
public class AdminDepartmentsController : Controller
{
    private readonly IDepartmentAdminService _departments;
    private readonly IHospitalAdminService _hospitals;

    public AdminDepartmentsController(IDepartmentAdminService departments, IHospitalAdminService hospitals)
    {
        _departments = departments;
        _hospitals = hospitals;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _departments.GetAllAsync());
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        var model = new DepartmentFormViewModel();
        await FillHospitalsAsync(model);
        return View("Form", model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DepartmentFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillHospitalsAsync(model);
            return View("Form", model);
        }

        var result = await _departments.CreateAsync(model.HospitalId, model.Name);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillHospitalsAsync(model);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Department added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _departments.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        return View("Form", new DepartmentFormViewModel
        {
            Id = item.Id,
            HospitalId = item.HospitalId,
            HospitalName = item.HospitalName,
            Name = item.Name
        });
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DepartmentFormViewModel model)
    {
        model.Id = id;

        var current = await _departments.GetByIdAsync(id);
        if (current is null)
            return NotFound();

        model.HospitalId = current.HospitalId;
        model.HospitalName = current.HospitalName;

        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _departments.UpdateAsync(id, model.Name);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Department updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SetActive/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        var result = await _departments.SetActiveAsync(id, active);

        if (result.Succeeded)
            TempData["AdminSuccess"] = active ? "Department activated." : "Department deactivated.";
        else
            TempData["AdminError"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private async Task FillHospitalsAsync(DepartmentFormViewModel model)
    {
        var hospitals = await _hospitals.GetAllAsync();
        model.Hospitals = hospitals
            .Select(h => new SelectListItem(h.Name, h.Id.ToString()))
            .ToList();
    }
}