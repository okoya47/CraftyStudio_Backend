namespace API_CRAFTISTIC.Models.DTO
{
    public class CartDto
    {
        public List<CartItemDto>  CartItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
