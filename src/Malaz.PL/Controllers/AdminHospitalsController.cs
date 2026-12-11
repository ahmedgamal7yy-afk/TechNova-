using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.PL.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Hospitals")]
public class AdminHospitalsController : Controller
{
    private readonly IHospitalAdminService _hospitals;
    private readonly IHospitalTypeAdminService _types;

    public AdminHospitalsController(IHospitalAdminService hospitals, IHospitalTypeAdminService types)
    {
        _hospitals = hospitals;
        _types = types;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _hospitals.GetAllAsync());
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        var model = new HospitalFormViewModel();
        await FillTypesAsync(model);
        return View("Form", model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HospitalFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillTypesAsync(model);
            return View("Form", model);
        }

        var result = await _hospitals.CreateAsync(ToInput(model));
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillTypesAsync(model);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Hospital added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _hospitals.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        var model = new HospitalFormViewModel
        {
            Id = item.Id,
            Name = item.Name,
            Address = item.Address,
            HospitalTypeId = item.HospitalTypeId,
            Latitude = item.Latitude,
            Longitude = item.Longitude,
            MaxArrivalMinutes = item.MaxArrivalMinutes
        };
        await FillTypesAsync(model);
        return View("Form", model);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HospitalFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            await FillTypesAsync(model);
            return View("Form", model);
        }

        var result = await _hospitals.UpdateAsync(id, ToInput(model));
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillTypesAsync(model);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Hospital updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SetActive/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        var result = await _hospitals.SetActiveAsync(id, active);

        if (result.Succeeded)
            TempData["AdminSuccess"] = active ? "Hospital activated." : "Hospital deactivated.";
        else
            TempData["AdminError"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private async Task FillTypesAsync(HospitalFormViewModel model)
    {
        var types = await _types.GetAllAsync();
        model.Types = types.Select(t => new SelectListItem(t.Name, t.Id.ToString())).ToList();
    }

    private static HospitalInputDto ToInput(HospitalFormViewModel m) =>
        new(m.Name, m.Address, m.HospitalTypeId, m.Latitude, m.Longitude, m.MaxArrivalMinutes);
}