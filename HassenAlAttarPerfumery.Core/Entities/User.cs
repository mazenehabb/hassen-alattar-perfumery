// ملف: Entities/User.cs
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace HassenAlAttarPerfumery.Core.Entities
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        // عناوين المستخدم
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

        // طلبات المستخدم
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        // المراجعات اللي كتبها
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        // المنتجات المفضلة
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();

        // سلة التسوق
        public virtual ShoppingCart? ShoppingCart { get; set; }
    }
}