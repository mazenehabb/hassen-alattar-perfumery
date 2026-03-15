// ملف: ProductDtos/ProductDto.cs (لما نجيب بيانات المنتج)
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsFeatured { get; set; }
        public string? TopNotes { get; set; }
        public string? HeartNotes { get; set; }
        public string? BaseNotes { get; set; }
        public double AverageRating { get; set; }

        // معلومات التصنيف (مبسطة)
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        // الصور (مبسطة)
        public List<ProductImageDto> Images { get; set; } = new();

        // الأحجام (مبسطة)
        public List<ProductSizeDto> AvailableSizes { get; set; } = new();
    }
}