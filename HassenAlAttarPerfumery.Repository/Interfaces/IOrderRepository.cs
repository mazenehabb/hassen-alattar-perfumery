using HassenAlAttarPerfumery.Core.Entities;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<IReadOnlyList<Order>> GetUserOrdersAsync(int userId);
        Task<IReadOnlyList<Order>> GetAllOrdersWithDetailsAsync();
        Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(string status);
        Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status, DateTime? expectedDate = null);
    }
}