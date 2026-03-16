using HassenAlAttarPerfumery.Core.Entities;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositories الخاصة
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }       // جديد
        // الوصول إلى أي Repository عام
        IGenericRepository<T> Repository<T>() where T : BaseEntity;

        // حفظ التغييرات
        Task<int> CompleteAsync();

        // Transactions
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}