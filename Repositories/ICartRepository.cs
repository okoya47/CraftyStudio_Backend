using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;

namespace API_CRAFTISTIC.Repositories;
public interface ICartRepository
{
    Task AddToCartAsync(string mailId, int productId, int quantity, string imageUrl);
    Task RemoveFromCartAsync(string mailId, Guid cartItemId);
    Task<List<CartItemDto>> GetCartItemsAsync(string mailId);
    Task<decimal> GetCartTotalAsync(string mailId);
    Task CheckoutAsync(string mailId);
    Task ClearCartAsync(string email);
    Task UpdateCartItemQuantityAsync(string email, Guid cartItemId, int count);
    Task<Guid> CreateOrderAsync(OrderDto dto);
    Task<OrderDto> GetOrderAsync(Guid orderId);
    Task<List<OrderDto>> GetOrdersListAsync(string mailId);
    Task DeleteOrderAsync(string mailId, Guid cartItemId);
    Task<List<AdminOrderDto>> Orders();
    Task<bool> UpdateOrderStatusAsync(Guid orderId, string status);
}
