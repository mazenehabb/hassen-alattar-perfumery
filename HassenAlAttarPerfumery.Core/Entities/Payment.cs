// ملف: Entities/Payment.cs
using HassenAlAttarPerfumery.Core.Enums;

namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;

        public PaymentMethod PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionId { get; set; }                 // من PayPal
        public string? PaymentStatus { get; set; }                 // Paid, Failed, Pending
        public DateTime PaymentDate { get; set; }
        public string? ResponseData { get; set; }                  // استجابة PayPal كاملة
    }
}