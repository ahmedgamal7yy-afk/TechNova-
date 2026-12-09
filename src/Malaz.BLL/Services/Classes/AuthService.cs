using Malaz.BLL.DTOs.Auth;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthResultDto> RegisterPatientAsync(
        string fullName,
        string nationalId,
        string email,
        string? phoneNumber,
        string password)
    {
        var resultDto = new AuthResultDto();

        var nationalIdExists = await _userManager.Users
            .AnyAsync(u => u.NationalId == nationalId);

        if (nationalIdExists)
        {
            resultDto.Errors.Add(new AuthErrorDto(nameof(nationalId), "This National ID is already registered."));
            return resultDto;
        }

        var existingEmail = await _userManager.FindByEmailAsync(email);
        if (existingEmail is not null)
        {
            resultDto.Errors.Add(new AuthErrorDto(nameof(email), "This email is already registered."));
            return resultDto;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            PhoneNumber = phoneNumber,
            FullName = fullName,
            NationalId = nationalId,
            IsActive = true
        };

        IdentityResult createResult;
        try
        {
            createResult = await _userManager.CreateAsync(user, password);
        }
        catch (DbUpdateException)
        {
            resultDto.Errors.Add(new AuthErrorDto(string.Empty, "Unable to create account due to duplicate or invalid data."));
            return resultDto;
        }

        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                resultDto.Errors.Add(new AuthErrorDto(string.Empty, error.Description));
            }
            return resultDto;
        }

        const string patientRole = "Patient";
        var roleResult = await _userManager.AddToRoleAsync(user, patientRole);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                resultDto.Errors.Add(new AuthErrorDto(string.Empty, error.Description));
            }
            return resultDto;
        }

        resultDto.Succeeded = true;
        resultDto.User = user;
        resultDto.Role = patientRole;
        return resultDto;
    }

    public async Task<AuthResultDto> ValidateAndGetUserForLoginAsync(string email, string password)
    {
        var resultDto = new AuthResultDto();

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            resultDto.Errors.Add(new AuthErrorDto(string.Empty, "Invalid email or password."));
            return resultDto;
        }

        if (!user.IsActive)
        {
            resultDto.Errors.Add(new AuthErrorDto(string.Empty, "This account is currently inactive."));
            return resultDto;
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
        {
            resultDto.Errors.Add(new AuthErrorDto(string.Empty, "Invalid email or password."));
            return resultDto;
        }

        var roles = await _userManager.GetRolesAsync(user);
        resultDto.Role = roles.Contains("Admin")
            ? "Admin"
            : roles.Contains("Receptionist")
                ? "Receptionist"
                : roles.FirstOrDefault() ?? "Patient";

        resultDto.Succeeded = true;
        resultDto.User = user;
        return resultDto;
    }
}