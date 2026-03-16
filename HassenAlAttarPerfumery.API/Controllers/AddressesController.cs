using HassenAlAttarPerfumery.Services.Interfaces;
using HassenAlAttarPerfumery.Shared.OrderDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HassenAlAttarPerfumery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;
        private readonly ILogger<AddressesController> _logger;

        public AddressesController(IAddressService addressService, ILogger<AddressesController> logger)
        {
            _addressService = addressService;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        private bool IsAdmin() => User.IsInRole("Admin");

        /// <summary>
        /// الحصول على كل عناوين المستخدم الحالي
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMyAddresses()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            var addresses = await _addressService.GetUserAddressesAsync(userId);
            return Ok(addresses);
        }

        /// <summary>
        /// الحصول على عنوان محدد
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            var isAdmin = IsAdmin();
            var address = await _addressService.GetAddressByIdAsync(id, userId, isAdmin);

            if (address == null)
                return NotFound();

            return Ok(address);
        }

        /// <summary>
        /// إضافة عنوان جديد
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] CreateAddressDto createAddressDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            try
            {
                var address = await _addressService.CreateAddressAsync(userId, createAddressDto);

                if (address == null)
                    return BadRequest(new { error = "فشل في إضافة العنوان" });

                return Ok(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في إضافة العنوان");
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// تحديث عنوان
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] UpdateAddressDto updateAddressDto)
        {
            if (id != updateAddressDto.Id)
                return BadRequest("رقم العنوان غير متطابق");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            try
            {
                var address = await _addressService.UpdateAddressAsync(userId, updateAddressDto);

                if (address == null)
                    return NotFound();

                return Ok(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تحديث العنوان");
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// حذف عنوان
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            var isAdmin = IsAdmin();
            var result = await _addressService.DeleteAddressAsync(id, userId, isAdmin);

            if (!result)
                return NotFound();

            return Ok(new { message = "تم حذف العنوان بنجاح" });
        }

        /// <summary>
        /// تعيين عنوان كافتراضي
        /// </summary>
        [HttpPut("{id}/set-default")]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Unauthorized();

            var address = await _addressService.SetDefaultAddressAsync(id, userId);

            if (address == null)
                return NotFound();

            return Ok(address);
        }
    }
}