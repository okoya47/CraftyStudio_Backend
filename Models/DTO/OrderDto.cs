namespace API_CRAFTISTIC.Models.DTO;

public class OrderDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public string Name { get; set; }
    public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
    public string OrderType { get; set; }
    public string Address { get; set; }
    public Users User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
