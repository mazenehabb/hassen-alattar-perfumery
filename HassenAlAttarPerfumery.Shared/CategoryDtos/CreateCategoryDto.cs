// ملف: CategoryDtos/CreateCategoryDto.cs
namespace HassenAlAttarPerfumery.Shared.CategoryDtos
{
    public class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}