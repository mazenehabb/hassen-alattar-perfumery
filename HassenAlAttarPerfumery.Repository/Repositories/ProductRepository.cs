// ملف: Repositories/ProductRepository.cs
using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Data;
using HassenAlAttarPerfumery.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HassenAlAttarPerfumery.Repository.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetProductWithDetailsAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Images)
                .Include(p => p.AvailableSizes)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Product>> GetAllProductsWithDetailsAsync()
        {
            return await _context.Products
                .Include(p => p.Images)
                .Include(p => p.AvailableSizes)
                .Include(p => p.Category)
                .ToListAsync();
        }
    }
}