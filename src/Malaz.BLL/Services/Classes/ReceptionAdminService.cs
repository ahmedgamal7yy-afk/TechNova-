using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Constants;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class ReceptionAdminService : IReceptionAdminService
{
    private readonly IUserRepository _users;
    private readonly IHospitalRepository _hospitals;
    private readonly IAuthService _auth;

    public ReceptionAdminService(IUserRepository users, IHospitalRepository hospitals, IAuthService auth)
    {
        _users = users;
        _hospitals = hospitals;
        _auth = auth;
    }

    public async Task<List<ReceptionAccountDto>> GetAllAsync()
    {
        return await _users.Query()
            .AsNoTracking()
            .Where(u => u.HospitalId != null)
            .OrderBy(u => u.FullName)
            .Select(u => new ReceptionAccountDto(
                u.Id,
                u.FullName,
                u.Email ?? string.Empty,
                u.PhoneNumber,
                u.NationalId,
                u.HospitalId,
                u.Hospital!.Name,
                u.IsActive))
            .ToListAsync();
    }

    public async Task<OperationResult> CreateAsync(
        string fullName,
        string nationalId,
        string email,
        string? phoneNumber,
        string password,
        int hospitalId)
    {
        if (!await _hospitals.Query().AnyAsync(h => h.Id == hospitalId))
            return OperationResult.Fail("Please choose a valid hospital.");

        var result = await _auth.CreateStaffAsync(
            fullName.Trim(),
            nationalId.Trim(),
            email.Trim(),
            string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim(),
            password,
            Roles.Receptionist,
            hospitalId);

        if (!result.Succeeded)
            return OperationResult.Fail(string.Join(" ", result.Errors.Select(e => e.Message)));

        return OperationResult.Ok();
    }

    public async Task<OperationResult> SetActiveAsync(string id, bool isActive)
    {
        var user = await _users.Query().FirstOrDefaultAsync(u => u.Id == id && u.HospitalId != null);
        if (user is null)
            return OperationResult.Fail("Account not found.");

        user.IsActive = isActive;
        _users.Update(user);
        await _users.SaveAsync();

        return OperationResult.Ok();
    }
}