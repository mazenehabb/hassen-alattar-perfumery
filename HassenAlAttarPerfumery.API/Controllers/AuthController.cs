using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Services.Interfaces;
using HassenAlAttarPerfumery.Shared.AuthDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HassenAlAttarPerfumery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<User> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public AuthController(
            IAuthService authService,
            UserManager<User> userManager,
            IUnitOfWork unitOfWork)
        {
            _authService = authService;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(registerDto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(loginDto);

            if (!result.IsSuccess)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost("create-admin")]
        [Authorize(Roles = "Admin")]  // رجعناها Admin-only بعد ما خلصنا من الإعداد
        public async Task<IActionResult> CreateAdmin([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.CreateAdminAsync(registerDto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetUserProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var profile = new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                ProfilePictureUrl = user.ProfilePictureUrl,
                MemberSince = user.CreatedAt,
                Roles = roles.ToList()
            };

            return Ok(profile);
        }

        [HttpGet("admin/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _userManager.Users.ToList();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? string.Empty,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Roles = roles.ToList()
                });
            }

            return Ok(userDtos);
        }

        [HttpGet("admin/dashboard/stats")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var totalProducts = await _unitOfWork.Repository<Product>().CountAsync();
            var totalOrders = await _unitOfWork.Repository<Order>().CountAsync();
            var totalUsers = await _userManager.Users.CountAsync();
            var totalCategories = await _unitOfWork.Repository<Category>().CountAsync();

            // إحصائيات إضافية
            var pendingOrders = await _unitOfWork.Repository<Order>()
                .FindAsync(o => o.Status == Core.Enums.OrderStatus.Pending);

            var recentOrders = await _unitOfWork.Repository<Order>()
                .GetPagedAsync(1, 5);

            return Ok(new
            {
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalUsers = totalUsers,
                TotalCategories = totalCategories,
                PendingOrders = pendingOrders.Count,
                RecentOrders = recentOrders.Select(o => new
                {
                    o.Id,
                    o.OrderNumber,
                    o.TotalAmount,
                    o.Status,
                    o.CreatedAt
                })
            });
        }
    }
}