// ملف: Interfaces/IUnitOfWork.cs
using HassenAlAttarPerfumery.Core.Entities;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // الوصول إلى أي Repository عام
        IGenericRepository<T> Repository<T>() where T : BaseEntity;

        // الـ Repositories الخاصة
        IProductRepository Products { get; }

        // حفظ التغييرات
        Task<int> CompleteAsync();

        // Transactions
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}