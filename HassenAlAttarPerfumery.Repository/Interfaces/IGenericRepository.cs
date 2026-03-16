// ملف: Interfaces/IGenericRepository.cs
using HassenAlAttarPerfumery.Core.Entities;
using System.Linq.Expressions;

namespace HassenAlAttarPerfumery.Repository.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // عمليات القراءة - كل البيانات
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize);

        // ⬇️⬇️⬇️ عمليات القراءة - النشطة فقط (IsDeleted = false) ⬇️⬇️⬇️
        Task<T?> GetActiveByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetAllActiveAsync(params Expression<Func<T, object>>[] includes);
        Task<IReadOnlyList<T>> GetActivePagedAsync(int page, int pageSize, params Expression<Func<T, object>>[] includes);
        Task<int> CountActiveAsync();

        // عمليات البحث
        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<IReadOnlyList<T>> FindActiveAsync(Expression<Func<T, bool>> predicate);

        // عمليات الكتابة
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);           // Hard Delete (حذف فعلي)
        void DeleteRange(IEnumerable<T> entities);

        // عمليات إحصائية
        Task<int> CountAsync();
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsActiveAsync(int id);
    }
}