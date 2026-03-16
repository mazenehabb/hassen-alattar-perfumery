using System.ComponentModel.DataAnnotations;

namespace HassenAlAttarPerfumery.Shared.OrderDtos
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public DateTime? ExpectedDeliveryDate { get; set; }
    }
}