using Malaz.BLL.DTOs.Auth;

namespace Malaz.BLL.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterPatientAsync(
        string fullName,
        string nationalId,
        string email,
        string? phoneNumber,
        string password);

    Task<AuthResultDto> CreateStaffAsync(
    string fullName,
    string nationalId,
    string email,
    string? phoneNumber,
    string password,
    string role,
    int? hospitalId);

    Task<AuthResultDto> ValidateAndGetUserForLoginAsync(
        string email,
        string password);
}