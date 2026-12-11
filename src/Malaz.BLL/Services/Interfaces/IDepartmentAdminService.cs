using Malaz.BLL.DTOs;

namespace Malaz.BLL.Services.Interfaces;

public interface IDepartmentAdminService
{
    Task<List<DepartmentAdminDto>> GetAllAsync();
    Task<DepartmentAdminDto?> GetByIdAsync(int id);
    Task<OperationResult> CreateAsync(int hospitalId, string name);
    Task<OperationResult> UpdateAsync(int id, string name);
    Task<OperationResult> SetActiveAsync(int id, bool isActive);
}