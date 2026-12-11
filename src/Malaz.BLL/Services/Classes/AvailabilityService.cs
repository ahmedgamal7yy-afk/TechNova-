using Malaz.BLL.DTOs;
using Malaz.BLL.Services.Interfaces;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;

namespace Malaz.BLL.Services.Classes;

public class AvailabilityService : IAvailabilityService
{
    private readonly IHospitalRepository _hospitalRepo;
    private readonly IBedRepository _bedRepo;
    private readonly IDepartmentRepository _departmentRepo;

    private readonly IHospitalTypeRepository _hospitalTypeRepo;

    public AvailabilityService(
        IHospitalRepository hospitalRepo,
        IBedRepository bedRepo,
        IDepartmentRepository departmentRepo,
        IHospitalTypeRepository hospitalTypeRepo)
    {
        _hospitalRepo = hospitalRepo;
        _bedRepo = bedRepo;
        _departmentRepo = departmentRepo;
        _hospitalTypeRepo = hospitalTypeRepo;
    }

    public async Task<List<LookupItemDto>> GetDepartmentsAsync()
    {
        var departments = await _departmentRepo.GetActiveDepartmentsAsync();

        return departments
            .Select(d => new LookupItemDto(d.Id, d.Name))
            .ToList();
    }

    public async Task<List<LookupItemDto>> GetHospitalTypesAsync()
    {
        var types = await _hospitalTypeRepo.GetActiveHospitalTypesAsync();

        return types
            .Select(t => new LookupItemDto(t.Id, t.Name))
            .ToList();
    }

    public async Task<List<AvailableHospitalDto>> SearchAvailableHospitalsByDepartmentNameAsync(
        string departmentName,
        BedType? bedType,
        double userLat,
        double userLng,
        int? hospitalTypeId = null,
        double averageSpeedKmPerHour = 40.0)
    {
        if (string.IsNullOrWhiteSpace(departmentName) || averageSpeedKmPerHour <= 0 || !IsValidCoordinates(userLat, userLng))
        {
            return [];
        }

        var hospitals = await _hospitalRepo.GetActiveHospitalsAsync(hospitalTypeId);
        var availableBeds = await _bedRepo.GetAvailableBedsByDepartmentNameAsync(departmentName, bedType);

        var bedCountsByHospital = availableBeds
            .Where(b => b.Department is not null)
            .GroupBy(b => b.Department.HospitalId)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = new List<AvailableHospitalDto>();

        foreach (var hospital in hospitals)
        {
            if (!bedCountsByHospital.TryGetValue(hospital.Id, out int availableCount) || availableCount <= 0)
            {
                continue;
            }

            if (!IsValidCoordinates(hospital.Latitude, hospital.Longitude))
            {
                continue;
            }

            double distanceKm = CalculateDistanceKm(userLat, userLng, hospital.Latitude, hospital.Longitude);
            int estimatedMinutes = (int)Math.Ceiling((distanceKm / averageSpeedKmPerHour) * 60.0);

            if (estimatedMinutes > hospital.MaxArrivalMinutes)
            {
                continue;
            }

            result.Add(new AvailableHospitalDto
            {
                HospitalId = hospital.Id,
                HospitalName = hospital.Name,
                HospitalTypeName = hospital.HospitalType?.Name ?? string.Empty,
                Address = hospital.Address,
                AvailableBedsCount = availableCount,
                DistanceKm = Math.Round(distanceKm, 2),
                EstimatedArrivalMinutes = estimatedMinutes
            });
        }

        return result
            .OrderBy(r => r.EstimatedArrivalMinutes)
            .ThenBy(r => r.DistanceKm)
            .ToList();
    }

    private static bool IsValidCoordinates(double lat, double lng)
    {
        return lat is >= -90.0 and <= 90.0 &&
               lng is >= -180.0 and <= 180.0 &&
               !double.IsNaN(lat) && !double.IsNaN(lng) &&
               !double.IsInfinity(lat) && !double.IsInfinity(lng);
    }

    private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;

        double dLat = DegreesToRadians(lat2 - lat1);
        double dLon = DegreesToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}