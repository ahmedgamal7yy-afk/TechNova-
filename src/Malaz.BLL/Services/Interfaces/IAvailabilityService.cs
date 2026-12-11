using Malaz.BLL.DTOs;
using Malaz.DAL.Enums;

namespace Malaz.BLL.Services.Interfaces;


public interface IAvailabilityService
{
    Task<List<LookupItemDto>> GetDepartmentsAsync();

    Task<List<LookupItemDto>> GetHospitalTypesAsync();

    Task<List<AvailableHospitalDto>> SearchAvailableHospitalsByDepartmentNameAsync(
        string departmentName,
        BedType? bedType,
        double userLat,
        double userLng,
        int? hospitalTypeId = null,
        double averageSpeedKmPerHour = 40.0);
}