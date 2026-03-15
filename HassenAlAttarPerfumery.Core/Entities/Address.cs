// ملف: Entities/Address.cs
namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Address : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;     // اسم المستلم
        public string PhoneNumber { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;        // المحافظة
        public string Country { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public bool IsDefault { get; set; } = false;             // العنوان الافتراضي

        // العلاقات
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
    }
}