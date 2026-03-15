// ملف: ProductDtos/CreateProductDto.cs (لما نضيف منتج جديد)
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsFeatured { get; set; } = false;
        public string? TopNotes { get; set; }
        public string? HeartNotes { get; set; }
        public string? BaseNotes { get; set; }
        public int CategoryId { get; set; }

        // الصور (اختياري)
        public List<CreateProductImageDto> Images { get; set; } = new();

        // الأحجام (اختياري)
        public List<CreateProductSizeDto> AvailableSizes { get; set; } = new();
    }
}