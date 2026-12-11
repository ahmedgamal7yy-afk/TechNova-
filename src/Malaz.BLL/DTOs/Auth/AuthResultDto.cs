using Malaz.DAL.Entities;

namespace Malaz.BLL.DTOs.Auth;

public class AuthResultDto
{
    public bool Succeeded { get; set; }
    public ApplicationUser? User { get; set; }
    public string? Role { get; set; }
    public List<AuthErrorDto> Errors { get; set; } = [];
}

