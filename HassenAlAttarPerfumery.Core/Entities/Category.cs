// ملف: Entities/Category.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        // علاقة الهرمية (تصنيف رئيسي وفرعي)
        public int? ParentCategoryId { get; set; }
        public virtual Category? ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();

        // المنتجات في هذا التصنيف
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}