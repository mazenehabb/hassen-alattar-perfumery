// ملف: ProductDtos/ProductSizeDto.cs
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class ProductSizeDto
    {
        public int Id { get; set; }
        public string Size { get; set; } = string.Empty;
        public decimal PriceAdjustment { get; set; }
        public int StockQuantity { get; set; }
    }
}