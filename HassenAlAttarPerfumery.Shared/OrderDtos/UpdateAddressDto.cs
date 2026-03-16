using System.ComponentModel.DataAnnotations;

namespace HassenAlAttarPerfumery.Shared.OrderDtos
{
    public class UpdateAddressDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "المدينة مطلوبة")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "المحافظة مطلوبة")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "الدولة مطلوبة")]
        public string Country { get; set; } = string.Empty;

        public string? PostalCode { get; set; }

        public bool IsDefault { get; set; }
    }
}