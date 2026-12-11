using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class HospitalTypeAdminService : IHospitalTypeAdminService
{
    private readonly IHospitalTypeRepository _repo;

    public HospitalTypeAdminService(IHospitalTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<HospitalTypeAdminDto>> GetAllAsync()
    {
        return await _repo.Query()
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new HospitalTypeAdminDto(t.Id, t.Name, t.Hospitals.Count))
            .ToListAsync();
    }

    public async Task<HospitalTypeAdminDto?> GetByIdAsync(int id)
    {
        return await _repo.Query()
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new HospitalTypeAdminDto(t.Id, t.Name, t.Hospitals.Count))
            .FirstOrDefaultAsync();
    }

    public async Task<OperationResult> CreateAsync(string name)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length == 0)
            return OperationResult.Fail("Name is required.");

        if (await _repo.Query().AnyAsync(t => t.Name == name))
            return OperationResult.Fail("This hospital type already exists.");

        _repo.Add(new HospitalType { Name = name });
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(int id, string name)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length == 0)
            return OperationResult.Fail("Name is required.");

        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            return OperationResult.Fail("Hospital type not found.");

        if (await _repo.Query().AnyAsync(t => t.Name == name && t.Id != id))
            return OperationResult.Fail("Another hospital type already uses this name.");

        entity.Name = name;
        _repo.Update(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            return OperationResult.Fail("Hospital type not found.");

        var hospitalsCount = await _repo.Query()
            .Where(t => t.Id == id)
            .Select(t => t.Hospitals.Count)
            .FirstOrDefaultAsync();

        if (hospitalsCount > 0)
            return OperationResult.Fail($"Cannot delete: {hospitalsCount} hospital(s) use this type.");

        _repo.Delete(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }
}