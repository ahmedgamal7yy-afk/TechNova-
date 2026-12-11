using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.BLL.Services.Classes;

public class DepartmentAdminService : IDepartmentAdminService
{
    private readonly IDepartmentRepository _repo;
    private readonly IHospitalRepository _hospitalRepo;

    public DepartmentAdminService(IDepartmentRepository repo, IHospitalRepository hospitalRepo)
    {
        _repo = repo;
        _hospitalRepo = hospitalRepo;
    }

    public async Task<List<DepartmentAdminDto>> GetAllAsync()
    {
        return await _repo.Query()
            .AsNoTracking()
            .OrderBy(d => d.Hospital.Name)
            .ThenBy(d => d.Name)
            .Select(d => new DepartmentAdminDto(
                d.Id, d.Name, d.HospitalId, d.Hospital.Name, d.IsActive, d.Beds.Count))
            .ToListAsync();
    }

    public async Task<DepartmentAdminDto?> GetByIdAsync(int id)
    {
        return await _repo.Query()
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentAdminDto(
                d.Id, d.Name, d.HospitalId, d.Hospital.Name, d.IsActive, d.Beds.Count))
            .FirstOrDefaultAsync();
    }

    public async Task<OperationResult> CreateAsync(int hospitalId, string name)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length == 0)
            return OperationResult.Fail("Name is required.");

        if (!await _hospitalRepo.Query().AnyAsync(h => h.Id == hospitalId))
            return OperationResult.Fail("Please choose a valid hospital.");

        if (await _repo.Query().AnyAsync(d => d.HospitalId == hospitalId && d.Name == name))
            return OperationResult.Fail("This hospital already has a department with this name.");

        _repo.Add(new Department { HospitalId = hospitalId, Name = name, IsActive = true });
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
            return OperationResult.Fail("Department not found.");

        if (await _repo.Query().AnyAsync(d => d.HospitalId == entity.HospitalId && d.Name == name && d.Id != id))
            return OperationResult.Fail("This hospital already has a department with this name.");

        entity.Name = name;
        _repo.Update(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }

    public async Task<OperationResult> SetActiveAsync(int id, bool isActive)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null)
            return OperationResult.Fail("Department not found.");

        entity.IsActive = isActive;
        _repo.Update(entity);
        await _repo.SaveAsync();

        return OperationResult.Ok();
    }
}