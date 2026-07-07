namespace API_CRAFTISTIC.Models.DTO;

public class AdminOrderDto
{
    public Guid Id { get; set; }
    public string ClientName { get; set; }
    public DateTime OrderedAt { get; set; }
    public string Status { get; set; }
}
