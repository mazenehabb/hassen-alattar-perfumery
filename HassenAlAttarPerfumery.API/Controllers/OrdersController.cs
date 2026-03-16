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
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        // الحصول على معرف المستخدم الحالي
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        // التحقق إذا كان المستخدم Admin
        private bool IsAdmin() => User.IsInRole("Admin");

        // =============== APIs المستخدم العادي ===============

        /// <summary>
        /// الحصول على طلبات المستخدم الحالي
        /// </summary>
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Unauthorized();

            var orders = await _orderService.GetUserOrdersAsync(userId);
            return Ok(orders);
        }

        /// <summary>
        /// الحصول على طلب محدد (المستخدم يشوف طلباته فقط)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Unauthorized();

            var isAdmin = IsAdmin();
            var order = await _orderService.GetOrderByIdAsync(id, userId, isAdmin);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        /// <summary>
        /// إنشاء طلب جديد
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (userId == 0)
                return Unauthorized();

            try
            {
                var order = await _orderService.CreateOrderAsync(userId, createOrderDto);

                if (order == null)
                    return BadRequest(new { error = "فشل إنشاء الطلب. تحقق من العنوان والمنتجات" });

                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في إنشاء الطلب");
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// إلغاء طلب (المستخدم يلغي طلباته فقط)
        /// </summary>
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Unauthorized();

            var isAdmin = IsAdmin();
            var result = await _orderService.CancelOrderAsync(id, userId, isAdmin);

            if (!result)
                return BadRequest(new { error = "لا يمكن إلغاء الطلب في هذه المرحلة" });

            return Ok(new { message = "تم إلغاء الطلب بنجاح" });
        }

        /// <summary>
        /// تتبع طلب برقم الطلب (بدون تسجيل دخول)
        /// </summary>
        [HttpGet("track/{orderNumber}")]
        [AllowAnonymous]
        public async Task<IActionResult> TrackOrder(string orderNumber)
        {
            var order = await _orderService.TrackOrderAsync(orderNumber);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        // =============== APIs المشرف ===============

        /// <summary>
        /// الحصول على كل الطلبات (للمشرف فقط)
        /// </summary>
        [HttpGet("admin/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        /// <summary>
        /// الحصول على طلبات بحالة معينة (للمشرف فقط)
        /// </summary>
        [HttpGet("admin/status/{status}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOrdersByStatus(string status)
        {
            var orders = await _orderService.GetOrdersByStatusAsync(status);
            return Ok(orders);
        }

        /// <summary>
        /// الحصول على آخر عدد معين من الطلبات (للمشرف فقط)
        /// </summary>
        [HttpGet("admin/recent/{count}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetRecentOrders(int count)
        {
            if (count > 50) count = 50;
            var orders = await _orderService.GetRecentOrdersAsync(count);
            return Ok(orders);
        }

        /// <summary>
        /// تحديث حالة طلب (للمشرف فقط)
        /// </summary>
        [HttpPut("admin/{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto updateDto)
        {
            if (id != updateDto.OrderId)
                return BadRequest("رقم الطلب غير متطابق");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = await _orderService.UpdateOrderStatusAsync(
                id,
                updateDto.Status,
                updateDto.ExpectedDeliveryDate);

            if (order == null)
                return NotFound();

            return Ok(order);
        }
    }
}