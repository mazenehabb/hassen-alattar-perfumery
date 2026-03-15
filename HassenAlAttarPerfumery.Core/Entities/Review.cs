// ملف: Entities/Review.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Review : BaseEntity
    {
        public int Rating { get; set; }               // من 1 لـ 5
        public string Comment { get; set; } = string.Empty;

        // العلاقات
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int UserId { get; set; }               // هيربط مع Identity بعدين
        // public virtual User User { get; set; } = null!;
    }
}