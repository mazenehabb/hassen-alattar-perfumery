// ملف: AuthDtos/AuthResponseDto.cs
namespace HassenAlAttarPerfumery.Shared.AuthDtos
{
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public List<string>? Roles { get; set; }
        public DateTime? Expiration { get; set; }
    }
}