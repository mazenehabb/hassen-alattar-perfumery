using System.ComponentModel.DataAnnotations;

namespace HassenAlAttarPerfumery.Shared.OrderDtos
{
    public class CreateOrderDto
    {
        [Required]
        public int AddressId { get; set; }

        public string? Notes { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "يجب إضافة منتج واحد على الأقل")]
        public List<CreateOrderItemDto> OrderItems { get; set; } = new();
    }
}