using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.PL.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Malaz.PL.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Reception")]
public class AdminReceptionController : Controller
{
    private readonly IReceptionAdminService _reception;
    private readonly IHospitalAdminService _hospitals;

    public AdminReceptionController(IReceptionAdminService reception, IHospitalAdminService hospitals)
    {
        _reception = reception;
        _hospitals = hospitals;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _reception.GetAllAsync());
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        var model = new ReceptionAccountFormViewModel();
        await FillHospitalsAsync(model);
        return View("Form", model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReceptionAccountFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillHospitalsAsync(model);
            return View("Form", model);
        }

        var result = await _reception.CreateAsync(
            model.FullName,
            model.NationalId,
            model.Email,
            model.PhoneNumber,
            model.Password,
            model.HospitalId);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await FillHospitalsAsync(model);
            return View("Form", model);
        }

        TempData["AdminSuccess"] = "Reception account created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SetActive")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool active)
    {
        var result = await _reception.SetActiveAsync(id, active);

        if (result.Succeeded)
            TempData["AdminSuccess"] = active ? "Account activated." : "Account deactivated.";
        else
            TempData["AdminError"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private async Task FillHospitalsAsync(ReceptionAccountFormViewModel model)
    {
        var hospitals = await _hospitals.GetAllAsync();
        model.Hospitals = hospitals
            .Where(h => h.IsActive)
            .Select(h => new SelectListItem(h.Name, h.Id.ToString()))
            .ToList();
    }
}