using EcommerceAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Data
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // DbSet for Categories
        public DbSet<Category> Categories { get; set; }
        // DbSet for Products
        public DbSet<Product> Products { get; set; }
        // DbSet for Orders
        public DbSet<Order> Orders { get; set; }
        // DbSet for OrderItems
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<OrderStatus> OrderStatuses { get; set; }

        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        public DbSet<WishlistItem> WishlistItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Additional model configurations can go here

            // Configure Category-Product relationship (One-to-Many)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade); // Prevent category deletion if products exist

            // Configure Order-OrderItem relationship (One-to-Many)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade); // If an order is deleted, its items are deleted

            // Configure OrderItem-Product relationship (Many-to-One)
            // THIS IS THE CRUCIAL PART FOR YOUR SCENARIO
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany() // Or specify if Product has a collection of OrderItems (less common for historical)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.SetNull); // <--- IMPORTANT: If Product is deleted, set ProductId in OrderItem to NULL.
                                                   // This requires ProductId to be nullable (int? instead of int).
                                                   // Let's make ProductId nullable in OrderItem.
                                                   // Adjust ProductId in OrderItem to be nullable:
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.ProductId)
                .IsRequired(false); // Make ProductId column nullable in DB


            // --- NEW: Configure Order-OrderStatus relationship (Many-to-One) ---
            modelBuilder.Entity<Order>()
                .HasOne(o => o.OrderStatus)
                .WithMany(os => os.Orders)
                .HasForeignKey(o => o.OrderStatusId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a status if orders are linked to it


            // Configure relationships for ShoppingCartItem
            modelBuilder.Entity<ShoppingCartItem>()
                .HasOne(sci => sci.User)
                .WithMany() // Assuming ApplicationUser doesn't explicitly list ShoppingCartItems
                .HasForeignKey(sci => sci.UserId)
                .OnDelete(DeleteBehavior.Cascade); // If user is deleted, their cart items are deleted

            modelBuilder.Entity<ShoppingCartItem>()
                .HasOne(sci => sci.Product)
                .WithMany() // Assuming Product doesn't explicitly list ShoppingCartItems
                .HasForeignKey(sci => sci.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // If product is deleted, remove from carts. Consider .SetNull if ProductId can be null.

            // Configure relationships for WishlistItem
            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.User)
                .WithMany()
                .HasForeignKey(wi => wi.UserId)
                .OnDelete(DeleteBehavior.Cascade); // If user is deleted, their wishlist items are deleted

            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.Product)
                .WithMany()
                .HasForeignKey(wi => wi.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // If product is deleted, remove from wishlists.

            // Add a unique constraint to prevent duplicate products in a user's wishlist
            modelBuilder.Entity<WishlistItem>()
                .HasIndex(wi => new { wi.UserId, wi.ProductId })
                .IsUnique();
        }
    }
}
