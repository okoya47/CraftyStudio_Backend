using Microsoft.EntityFrameworkCore;

namespace API_CRAFTISTIC.Models;

public class OrderItem
{
    public int OrderItemId { get; set; }
    public Guid OrderId { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    [Precision(18, 4)]
    public decimal PriceAtPurchase { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;

    public string ImageUrl { get; set; }
}

