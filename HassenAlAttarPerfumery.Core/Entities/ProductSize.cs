// ملف: Entities/ProductSize.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class ProductSize : BaseEntity
    {
        public string Size { get; set; } = string.Empty;    // مثلاً: "50ml", "100ml"
        public decimal PriceAdjustment { get; set; }        // فرق السعر عن السعر الأساسي
        public int StockQuantity { get; set; }              // كمية هذا الحجم

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}