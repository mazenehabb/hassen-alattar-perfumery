// ملف: Entities/ProductImage.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; } = false;    // الصورة الرئيسية
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}