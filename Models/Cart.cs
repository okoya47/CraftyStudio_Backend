namespace API_CRAFTISTIC.Models;

public class Cart
{
    public int CartId { get; set; }
    public int? UserId { get; set; }
    public string EmailId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Users? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
