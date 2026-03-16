// ملف: AuthDtos/UserDto.cs
namespace HassenAlAttarPerfumery.Shared.AuthDtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public List<string>? Roles { get; set; }
    }
}