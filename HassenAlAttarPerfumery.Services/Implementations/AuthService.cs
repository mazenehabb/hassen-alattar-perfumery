// ملف: Services/Implementations/AuthService.cs
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Services.Interfaces;
using HassenAlAttarPerfumery.Shared.AuthDtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HassenAlAttarPerfumery.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // Check if user exists
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "البريد الإلكتروني مسجل بالفعل"
                };
            }

            // Create new user
            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"فشل التسجيل: {errors}"
                };
            }

            // Add to Customer role by default
            await _userManager.AddToRoleAsync(user, "Customer");

            // Create shopping cart for user
            var shoppingCart = new ShoppingCart { UserId = user.Id };
            await _unitOfWork.Repository<ShoppingCart>().AddAsync(shoppingCart);
            await _unitOfWork.CompleteAsync();

            // Generate token
            var token = await GenerateJwtTokenAsync(user);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "تم التسجيل بنجاح",
                Token = token,
                Email = user.Email,
                UserName = $"{user.FirstName} {user.LastName}",
                Roles = new List<string> { "Customer" },
                Expiration = DateTime.UtcNow.AddDays(30)
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة"
                };
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة"
                };
            }

            if (!user.IsActive)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "الحساب غير نشط. تواصل مع الدعم"
                };
            }

            var token = await GenerateJwtTokenAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "تم تسجيل الدخول بنجاح",
                Token = token,
                Email = user.Email,
                UserName = $"{user.FirstName} {user.LastName}",
                Roles = roles.ToList(),
                Expiration = DateTime.UtcNow.AddDays(30)
            };
        }

        public async Task<AuthResponseDto> CreateAdminAsync(RegisterDto registerDto)
        {
            // Create admin user (similar to register but with Admin role)
            var result = await RegisterAsync(registerDto);

            if (result.IsSuccess && result.Email != null)
            {
                var user = await _userManager.FindByEmailAsync(result.Email);
                if (user != null)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                }
            }

            return result;
        }

        public async Task<bool> AssignRoleAsync(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return false;

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new Role { Name = roleName });
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            return result.Succeeded;
        }

        public Task LogoutAsync()
        {
            // JWT is stateless, so logout is handled client-side
            return Task.CompletedTask;
        }

        private async Task<string> GenerateJwtTokenAsync(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JWT:Key"] ?? "YourSuperSecretKeyHereAtLeast32CharactersLong");

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("firstName", user.FirstName),
                new Claim("lastName", user.LastName)
            };

            // Add roles as claims
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(30),
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}