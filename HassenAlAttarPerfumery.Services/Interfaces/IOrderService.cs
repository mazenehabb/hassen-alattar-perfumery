using HassenAlAttarPerfumery.Shared.OrderDtos;

namespace HassenAlAttarPerfumery.Services.Interfaces
{
    public interface IOrderService
    {
        // للمستخدم العادي
        Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId, bool isAdmin);
        Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(int userId);
        Task<OrderDto?> CreateOrderAsync(int userId, CreateOrderDto createOrderDto);
        Task<bool> CancelOrderAsync(int orderId, int userId, bool isAdmin);

        // للتتبع (بدون تسجيل)
        Task<OrderDto?> TrackOrderAsync(string orderNumber);

        // للمشرف فقط
        Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync();
        Task<IReadOnlyList<OrderDto>> GetOrdersByStatusAsync(string status);
        Task<IReadOnlyList<OrderDto>> GetRecentOrdersAsync(int count);
        Task<OrderDto?> UpdateOrderStatusAsync(int orderId, string status, DateTime? expectedDate = null);
    }
}