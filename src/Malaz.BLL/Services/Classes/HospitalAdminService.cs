using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class HospitalAdminService : IHospitalAdminService
{
    private readonly IHospitalRepository _repo;
    private readonly IHospitalTypeRepository _typeRepo;

    public HospitalAdminService(IHospitalRepository repo, IHospitalTypeRepository typeRepo)
    {
        _repo = repo;
        _typeRepo = typeRepo;
    }

    public async Task<List<HospitalAdminDto>> GetAllAsync()
    {
        return await _repo.Query()
            .AsNoTracking()
            .OrderBy(h => h.Name)
            .Select(h => new HospitalAdminDto(
                h.Id, h.Name, h.Address, h.HospitalTypeId, h.HospitalType.Name,
                h.Latitude, h.Longitude, h.MaxArrivalMinutes, h.IsActive,
                h.Departments.Count))
            .ToListAsync();
    }

    public async Task<HospitalAdminDto?> GetByIdAsync(int id)
    {
        return await _repo.Query()
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HospitalAdminDto(
                h.Id, h.Name, h.Address, h.HospitalTypeId, h.HospitalType.Name,
                h.Latitude, h.Longitude, h.MaxArrivalMinutes, h.IsActive,
                h.Departments.Count))
            .FirstOrDefaultAsync();
    }

    public async Task<OperationResult> CreateAsync(HospitalInputDto input)
    {
        var error = await ValidateAsync(input);
        if (error is not null)
            return OperationResult.Fail(error);

        var name = input.Name.Trim();
        if (await _repo.Query().AnyAsync(h => h.Name == name))
            return OperationResult.Fail("A hospital with this name already exists.");

        _repo.Add(new Hospital
        {
            Name = name,
            Address = input.Address.Trim(),
            HospitalTypeId = input.HospitalTypeId,
            Latitude = input.Latitude,
            Longitude = input.Longitude,
            MaxArrivalMinutes = input.MaxArrivalMinutes,
            IsActive = true
        });
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(int id, HospitalInputDto input)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            return OperationResult.Fail("Hospital not found.");

        var error = await ValidateAsync(input);
        if (error is not null)
            return OperationResult.Fail(error);

        var name = input.Name.Trim();
        if (await _repo.Query().AnyAsync(h => h.Name == name && h.Id != id))
            return OperationResult.Fail("Another hospital already uses this name.");

        entity.Name = name;
        entity.Address = input.Address.Trim();
        entity.HospitalTypeId = input.HospitalTypeId;
        entity.Latitude = input.Latitude;
        entity.Longitude = input.Longitude;
        entity.MaxArrivalMinutes = input.MaxArrivalMinutes;

        _repo.Update(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    public async Task<OperationResult> SetActiveAsync(int id, bool isActive)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            return OperationResult.Fail("Hospital not found.");

        entity.IsActive = isActive;
        _repo.Update(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    private async Task<string?> ValidateAsync(HospitalInputDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return "Name is required.";

        if (string.IsNullOrWhiteSpace(input.Address))
            return "Address is required.";

        if (input.MaxArrivalMinutes <= 0)
            return "Max arrival minutes must be greater than zero.";

        if (input.Latitude is < -90 or > 90)
            return "Latitude must be between -90 and 90.";

        if (input.Longitude is < -180 or > 180)
            return "Longitude must be between -180 and 180.";

        if (!await _typeRepo.Query().AnyAsync(t => t.Id == input.HospitalTypeId))
            return "Please choose a valid hospital type.";

        return null;
    }
}