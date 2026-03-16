// ملف: Services/Interfaces/IAuthService.cs
using HassenAlAttarPerfumery.Shared.AuthDtos;

namespace HassenAlAttarPerfumery.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> CreateAdminAsync(RegisterDto registerDto);
        Task<bool> AssignRoleAsync(string email, string roleName);
        Task LogoutAsync();
    }
}