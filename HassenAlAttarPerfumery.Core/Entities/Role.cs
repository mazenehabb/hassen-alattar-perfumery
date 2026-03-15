// ملف: Entities/Role.cs
using Microsoft.AspNetCore.Identity;

namespace HassenAlAttarPerfumery.Core.Entities
{
    public class Role : IdentityRole<int>
    {
        // لو عايز تضيف حاجات إضافية للأدوار
        public string? Description { get; set; }
    }
}