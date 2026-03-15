// ملف: ProductDtos/CreateProductImageDto.cs
namespace HassenAlAttarPerfumery.Shared.ProductDtos
{
    public class CreateProductImageDto
    {
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; } = false;
    }
}