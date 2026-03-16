namespace HassenAlAttarPerfumery.Shared.CategoryDtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public List<CategoryDto> SubCategories { get; set; } = new();

        // للتصنيفات الفرعية بدون Products عشان نقلل الحجم
        public int ProductsCount { get; set; }
    }
}