using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_CRAFTISTIC.Models;

public class CartItem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid CartItemId { get; set; } // Updated to use Guid
    public int CartId { get; set; }
    public string MailId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public string ImageUrl { get; set; }
    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
}



