namespace Malaz.BLL.DTOs;

public record HospitalAdminDto(
    int Id,
    string Name,
    string Address,
    int HospitalTypeId,
    string TypeName,
    double Latitude,
    double Longitude,
    int MaxArrivalMinutes,
    bool IsActive,
    int DepartmentsCount);

public record HospitalInputDto(
    string Name,
    string Address,
    int HospitalTypeId,
    double Latitude,
    double Longitude,
    int MaxArrivalMinutes);