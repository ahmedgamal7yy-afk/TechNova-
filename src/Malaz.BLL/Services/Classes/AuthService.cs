using Malaz.BLL.DTOs.Auth;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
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

        const string patientRole = Roles.Patient;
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

    public async Task<AuthResultDto> ValidateAndGetUserForLoginAsync(
        string email,
        string password)
    {
        var resultDto = new AuthResultDto();

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            resultDto.Errors.Add(new AuthErrorDto(
                string.Empty,
                "Invalid email or password."));
            return resultDto;
        }

        if (!user.IsActive)
        {
            resultDto.Errors.Add(new AuthErrorDto(
                string.Empty,
                "This account is currently inactive."));
            return resultDto;
        }

        // 1) already locked out?
        if (await _userManager.IsLockedOutAsync(user))
        {
            resultDto.Errors.Add(new AuthErrorDto(
                string.Empty,
                BuildLockoutMessage(
                    await _userManager.GetLockoutEndDateAsync(user))));
            return resultDto;
        }

        // 2) wrong password: count it
        var passwordValid = await _userManager
            .CheckPasswordAsync(user, password);

        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);

            var message = await _userManager.IsLockedOutAsync(user)
                ? BuildLockoutMessage(
                    await _userManager.GetLockoutEndDateAsync(user))
                : "Invalid email or password.";

            resultDto.Errors.Add(new AuthErrorDto(
                string.Empty,
                message));
            return resultDto;
        }

        // 3) success: reset the counter
        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        resultDto.Role = roles.Contains(Roles.Admin)
            ?Roles.Admin
            : roles.Contains(Roles.Receptionist)
                ? Roles.Receptionist
                : roles.FirstOrDefault() ?? Roles.Patient;

        resultDto.Succeeded = true;
        resultDto.User = user;
        return resultDto;
    }

    private static string BuildLockoutMessage(DateTimeOffset? lockoutEnd)
    {
        if (lockoutEnd is null || lockoutEnd <= DateTimeOffset.UtcNow)
        {
            return "Too many failed attempts. Please try again.";
        }

        var minutes = Math.Max(
            1,
            (int)Math.Ceiling(
                (lockoutEnd.Value - DateTimeOffset.UtcNow).TotalMinutes));

        return $"Too many failed attempts. The account is locked. "
            + $"Try again in {minutes} minutes.";
    }

    public async Task<AuthResultDto> CreateStaffAsync(
     string fullName,
     string nationalId,
     string email,
     string? phoneNumber,
     string password,
     string role,
     int? hospitalId)
    {
        var resultDto = new AuthResultDto();

        if (role != Roles.Receptionist && role != Roles.Admin)
        {
            resultDto.Errors.Add(new AuthErrorDto(nameof(role), "Invalid staff role."));
            return resultDto;
        }

        if (role == Roles.Receptionist && hospitalId is null)
        {
            resultDto.Errors.Add(new AuthErrorDto(nameof(hospitalId), "A receptionist must belong to a hospital."));
            return resultDto;
        }

        if (await _userManager.Users.AnyAsync(u => u.NationalId == nationalId))
        {
            resultDto.Errors.Add(new AuthErrorDto(nameof(nationalId), "This National ID is already registered."));
            return resultDto;
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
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
            HospitalId = role == Roles.Receptionist ? hospitalId : null,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
                resultDto.Errors.Add(new AuthErrorDto(string.Empty, error.Description));
            return resultDto;
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
                resultDto.Errors.Add(new AuthErrorDto(string.Empty, error.Description));
            return resultDto;
        }

        resultDto.Succeeded = true;
        resultDto.User = user;
        resultDto.Role = role;
        return resultDto;
    }


}