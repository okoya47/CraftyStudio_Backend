namespace API_CRAFTISTIC.Models.DTO;

public class UserDto
{
    public int Id { get; set; }
    
    public string Name { get; set; }

    public string Email { get; set; }
    public string Role { get; set; }
    public int PendingOrder { get; set; }
}
