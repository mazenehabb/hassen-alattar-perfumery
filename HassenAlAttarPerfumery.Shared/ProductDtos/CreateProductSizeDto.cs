// ملف: ProductDtos/CreateProductSizeDto.cs
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class CreateProductSizeDto
    {
        public string Size { get; set; } = string.Empty;
        public decimal PriceAdjustment { get; set; }
        public int StockQuantity { get; set; }
    }
}