using Malaz.BLL.DTOs;

namespace Malaz.BLL.Services.Interfaces;

public interface IReceptionAdminService
{
    Task<List<ReceptionAccountDto>> GetAllAsync();

    Task<OperationResult> CreateAsync(
        string fullName,
        string nationalId,
        string email,
        string? phoneNumber,
        string password,
        int hospitalId);

    Task<OperationResult> SetActiveAsync(string id, bool isActive);
}