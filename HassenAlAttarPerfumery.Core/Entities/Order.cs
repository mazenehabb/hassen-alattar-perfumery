// ملف: Entities/Order.cs
using HassenAlAttarPerfumery.Core.Enums;

namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;   // رقم الطلب الفريد

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int? AddressId { get; set; }                       // عنوان الشحن
        public virtual Address? ShippingAddress { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; }
        public string? PaymentIntentId { get; set; }              // من PayPal أو Stripe

        public decimal SubTotal { get; set; }                     // المجموع قبل الضريبة والشحن
        public decimal TaxAmount { get; set; }                    // قيمة الضريبة
        public decimal ShippingCost { get; set; }                 // تكلفة الشحن
        public decimal DiscountAmount { get; set; }               // قيمة الخصم
        public decimal TotalAmount { get; set; }                  // المجموع النهائي

        public string? Notes { get; set; }                        // ملاحظات الطلب

        // عناصر الطلب
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // تاريخ التوصيل المتوقع
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
    }
}