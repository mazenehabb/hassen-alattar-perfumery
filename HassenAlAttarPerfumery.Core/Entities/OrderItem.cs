// ملف: Entities/OrderItem.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public string ProductName { get; set; } = string.Empty;   // اسم المنتج وقت الطلب
        public decimal UnitPrice { get; set; }                     // سعر الوحدة وقت الطلب
        public int Quantity { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}