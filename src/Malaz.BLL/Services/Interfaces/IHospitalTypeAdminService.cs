using Malaz.BLL.DTOs;

namespace Malaz.BLL.Services.Interfaces;

public interface IHospitalTypeAdminService
{
    Task<List<HospitalTypeAdminDto>> GetAllAsync();
    Task<HospitalTypeAdminDto?> GetByIdAsync(int id);
    Task<OperationResult> CreateAsync(string name);
    Task<OperationResult> UpdateAsync(int id, string name);
    Task<OperationResult> DeleteAsync(int id);
}