using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace API_CRAFTISTIC.Models.DTO
{
    public class CartItemDto
    {
        public Guid Id { get; set; } // Updated to use Guid
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; } = 0;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        // User mail
        public string UserMail { get; set; } = string.Empty;
    }
}
