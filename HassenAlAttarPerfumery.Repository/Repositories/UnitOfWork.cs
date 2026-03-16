using HassenAlAttarPerfumery.Core.Entities;
using HassenAlAttarPerfumery.Repository.Data;
using HassenAlAttarPerfumery.Repository.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Concurrent;

namespace HassenAlAttarPerfumery.Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly ConcurrentDictionary<string, object> _repositories;
        private IDbContextTransaction? _currentTransaction;

        // الـ Repositories الخاصة
        private IProductRepository? _productRepository;
        private IOrderRepository? _orderRepository;  // جديد

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            _repositories = new ConcurrentDictionary<string, object>();
        }

        // Product Repository
        public IProductRepository Products =>
            _productRepository ??= new ProductRepository(_context);

        // Order Repository - جديد
        public IOrderRepository Orders =>
            _orderRepository ??= new OrderRepository(_context);

        // الـ Generic Repository
        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var typeName = typeof(T).Name;

            return (IGenericRepository<T>)_repositories.GetOrAdd(typeName, t =>
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _context);
                return repositoryInstance!;
            });
        }

        // حفظ التغييرات
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // Transactions
        public async Task BeginTransactionAsync()
        {
            _currentTransaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await CompleteAsync();
                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                _currentTransaction?.Dispose();
                _currentTransaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.RollbackAsync();
                }
            }
            finally
            {
                _currentTransaction?.Dispose();
                _currentTransaction = null;
            }
        }

        // Dispose
        public void Dispose()
        {
            _context.Dispose();
            _currentTransaction?.Dispose();
        }
    }
}