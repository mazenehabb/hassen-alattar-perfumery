// ملف: Entities/Wishlist.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Wishlist : BaseEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}