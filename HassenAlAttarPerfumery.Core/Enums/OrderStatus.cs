// ملف: Enums/OrderStatus.cs
namespace HassenAlAttarPerfumery.Core.Enums
{
    public enum OrderStatus
    {
        Pending = 1,        // في انتظار الدفع
        Processing = 2,     // قيد التجهيز
        Shipped = 3,        // تم الشحن
        Delivered = 4,      // تم التوصيل
        Cancelled = 5,      // ملغي
        Refunded = 6        // تم الاسترجاع
    }
}