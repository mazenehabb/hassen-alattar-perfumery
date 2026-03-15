// ملف: Entities/ShoppingCart.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class ShoppingCart : BaseEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        // عناصر السلة
        public virtual ICollection<ShoppingCartItem> Items { get; set; } = new List<ShoppingCartItem>();

        // المجموع الكلي (يحسب آلياً)
        public decimal TotalAmount => Items.Sum(x => x.TotalPrice);
    }
}