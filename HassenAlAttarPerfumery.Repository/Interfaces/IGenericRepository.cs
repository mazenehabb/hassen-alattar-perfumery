// ملف: Interfaces/IGenericRepository.cs
using HassenAlAttarPerfumery.Core.Entities;
using System.Linq.Expressions;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // عمليات القراءة
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize);

        // عمليات البحث
        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // عمليات الكتابة
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        // عمليات إحصائية
        Task<int> CountAsync();
        Task<bool> ExistsAsync(int id);
    }
}