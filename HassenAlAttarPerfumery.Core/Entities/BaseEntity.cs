// ملف: Entities/BaseEntity.cs (كلاس أساسي كل الـ Entities هترث منه)
namespace HassenAlAttarPerfumery.Core.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;  // Soft Delete
    }
}