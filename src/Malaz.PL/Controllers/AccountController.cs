using Malaz.BLL.DTOs.Auth;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.DAL.Entities;
using Malaz.PL.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Malaz.PL.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        IAuthService authService,
        SignInManager<ApplicationUser> signInManager)
    {
        _authService = authService;
        _signInManager = signInManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterPatientAsync(
            model.FullName,
            model.NationalId,
            model.Email,
            model.PhoneNumber,
            model.Password);

        if (!result.Succeeded || result.User is null)
        {
            AddAuthErrorsToModelState(result);
            return View(model);
        }

        await _signInManager.SignInAsync(result.User, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.ValidateAndGetUserForLoginAsync(model.Email, model.Password);

        if (!result.Succeeded || result.User is null)
        {
            AddAuthErrorsToModelState(result);
            return View(model);
        }

        await _signInManager.SignInAsync(result.User, isPersistent: model.RememberMe);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return result.Role switch
        {
            Roles.Admin => RedirectToAction("Index", "Admin"),
            Roles.Receptionist => RedirectToAction("Index", "Reception"),
            _ => RedirectToAction("Index", "Home")
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private void AddAuthErrorsToModelState(AuthResultDto result)
    {
        foreach (var error in result.Errors)
        {
            string key = string.IsNullOrWhiteSpace(error.Field)
                ? string.Empty
                : char.ToUpperInvariant(error.Field[0]) + error.Field[1..];

            ModelState.AddModelError(key, error.Message);
        }
    }
}