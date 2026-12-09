using Malaz.DAL.Entities;

namespace Malaz.BLL.DTOs.Auth;

public class AuthResultDto
{
    public bool Succeeded { get; set; }
    public ApplicationUser? User { get; set; }
    public string? Role { get; set; }
    public List<AuthErrorDto> Errors { get; set; } = [];
}

public class AuthErrorDto
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public AuthErrorDto(string field, string message)
    {
        Field = field;
        Message = message;
    }
}