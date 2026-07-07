using API_CRAFTISTIC.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_CRAFTISTIC.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        public string Description { get; set; }

        // Foreign key
        public int CategoryId { get; set; }

        // Navigation property to Category
        [JsonIgnore]
        public Category Category { get; set; }
       

        // Property to store the image path
        public string ImagePath { get; set; }
        public string ImagePath1 { get; set; }
        public string ImagePath2 { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

