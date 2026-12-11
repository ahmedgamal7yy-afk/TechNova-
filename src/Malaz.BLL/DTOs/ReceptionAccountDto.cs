namespace Malaz.BLL.DTOs;

public record ReceptionAccountDto(
    string Id,
    string FullName,
    string Email,
    string? PhoneNumber,
    string NationalId,
    int? HospitalId,
    string HospitalName,
    bool IsActive);