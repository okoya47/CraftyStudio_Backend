using API_CRAFTISTIC.Helpers;
using API_CRAFTISTIC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MpesaAPI.Model;

namespace API_CRAFTISTIC.DBContext
{
    public class craftisticDB : DbContext
    {
        public craftisticDB(DbContextOptions<craftisticDB> options) : base(options)
        {
        }

        public DbSet<Users> users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<StkPushTransaction> StkPushTransactions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Table mapping for Users
            modelBuilder.Entity<Users>().ToTable("users");

            // Table mapping for Users
            modelBuilder.Entity<CartItem>().ToTable("CartItems");


            // Fluent API to configure the one-to-many relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category) // Each Product has one Category
                .WithMany(c => c.Products) // Each Category has many Products
                .HasForeignKey(p => p.CategoryId); // Foreign Key

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).HasPrecision(18, 2); // Adjust as needed
            });

            // Configure Id to use a default value of NEWID() for CartItems
            modelBuilder.Entity<CartItem>()
                .Property(c => c.CartItemId)
                .HasDefaultValueSql("NEWID()");
        }
    }
}
