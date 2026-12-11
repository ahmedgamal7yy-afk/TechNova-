
namespace Malaz.BLL.DTOs.Auth
{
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
}
