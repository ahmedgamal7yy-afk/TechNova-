using Malaz.BLL.DTOs;

namespace Malaz.BLL.Services.Interfaces;

public interface IHospitalAdminService
{
    Task<List<HospitalAdminDto>> GetAllAsync();
    Task<HospitalAdminDto?> GetByIdAsync(int id);
    Task<OperationResult> CreateAsync(HospitalInputDto input);
    Task<OperationResult> UpdateAsync(int id, HospitalInputDto input);
    Task<OperationResult> SetActiveAsync(int id, bool isActive);
}