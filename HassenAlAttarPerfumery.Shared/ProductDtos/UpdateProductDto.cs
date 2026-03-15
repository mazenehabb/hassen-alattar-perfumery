// ملف: ProductDtos/UpdateProductDto.cs (لما نعدل منتج)
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class UpdateProductDto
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
        public int CategoryId { get; set; }
    }
}