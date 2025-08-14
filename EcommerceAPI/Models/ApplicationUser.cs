using Microsoft.AspNetCore.Identity;

namespace EcommerceAPI.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Navigation property for user's orders
        public ICollection<Order>? Orders { get; set; }
    }
}
