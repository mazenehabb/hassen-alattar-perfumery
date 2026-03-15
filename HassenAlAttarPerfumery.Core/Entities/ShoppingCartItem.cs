// ملف: Entities/ShoppingCartItem.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class ShoppingCartItem : BaseEntity
    {
        public int ShoppingCartId { get; set; }
        public virtual ShoppingCart ShoppingCart { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }          // سعر الوحدة وقت الإضافة
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}