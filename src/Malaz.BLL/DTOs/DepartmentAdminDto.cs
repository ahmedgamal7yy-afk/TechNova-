namespace Malaz.BLL.DTOs;

public record DepartmentAdminDto(
    int Id,
    string Name,
    int HospitalId,
    string HospitalName,
    bool IsActive,
    int BedsCount);