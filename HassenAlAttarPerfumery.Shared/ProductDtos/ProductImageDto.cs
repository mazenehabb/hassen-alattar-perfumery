// ملف: ProductDtos/ProductImageDto.cs
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}