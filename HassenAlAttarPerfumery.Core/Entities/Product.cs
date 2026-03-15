// ملف: Entities/Product.cs
using HassenAlAttarPerfumery.Core.Enums;

namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }  // سعر بعد الخصم
        public int StockQuantity { get; set; }       // الكمية المتاحة
        public bool IsFeatured { get; set; }         // منتج مميز

        // المكونات (اختياري)
        public string? TopNotes { get; set; }        // مقدمة العطر
        public string? HeartNotes { get; set; }      // قلب العطر
        public string? BaseNotes { get; set; }       // قاعدة العطر

        // العلاقات
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        // صور المنتج (واحد أو أكثر)
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        // الأحجام المتاحة
        public virtual ICollection<ProductSize> AvailableSizes { get; set; } = new List<ProductSize>();

        // التقييمات
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        // متوسط التقييم (يحسب آلياً)
        public double AverageRating { get; set; }
    }
}