// ملف: Interfaces/IProductRepository.cs
using HassenAlAttarPerfumery.Core.Entities;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        // هانضيف بعدين methods مخصوصة للمنتج
        Task<Product?> GetProductWithDetailsAsync(int id);
        Task<IReadOnlyList<Product>> GetAllProductsWithDetailsAsync();
    }
}