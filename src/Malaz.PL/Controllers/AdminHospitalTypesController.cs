using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.PL.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Malaz.PL.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/HospitalTypes")]
public class AdminHospitalTypesController : Controller
{
    private readonly IHospitalTypeAdminService _service;

    public AdminHospitalTypesController(IHospitalTypeAdminService service)
    {
        _service = service;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var items = await _service.GetAllAsync();
        return View(items);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View("Form", new HospitalTypeFormViewModel());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HospitalTypeFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _service.CreateAsync(model.Name);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(model.Name), result.Error!);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Hospital type added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        return View("Form", new HospitalTypeFormViewModel { Id = item.Id, Name = item.Name });
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HospitalTypeFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _service.UpdateAsync(id, model.Name);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(model.Name), result.Error!);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Hospital type updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (result.Succeeded)
            TempData["AdminSuccess"] = "Hospital type deleted.";
        else
            TempData["AdminError"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}