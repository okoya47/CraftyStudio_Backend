using API_CRAFTISTIC.Helpers;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.Repositories;
using API_CRAFTISTIC.UtilityService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
//[Authorize] // Ensures only authenticated users can access
public class CartController : ControllerBase
{
    private readonly ICartRepository _cartRepository;
    private readonly IEmailService _emailService;

    public CartController(ICartRepository cartRepository, IEmailService emailService)
    {
        _cartRepository = cartRepository;
        this._emailService = emailService;
    }

    private string GetUserEmail()
    {
        //return "Antony.okoya@gmail.com";
        return User.FindFirst(ClaimTypes.Email)?.Value;
        // return null;
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] CartItemDto item)
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        await _cartRepository.AddToCartAsync(email, item.ProductId, item.Quantity, item.ImageUrl);
        return Ok(new { message = "Item added to cart" });
    }

    [HttpGet("items")]
    public async Task<IActionResult> GetCartItems()
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");
        var items = await _cartRepository.GetCartItemsAsync(email);
        var total = items.Sum(i => i.Price * i.Quantity);

        var cart = new CartDto
        {
            CartItems = items,
            TotalAmount = total
        };

        return Ok(cart);
    }

    [HttpDelete("remove/{cartItemId}")]
    public async Task<IActionResult> RemoveFromCart(Guid cartItemId)
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        await _cartRepository.RemoveFromCartAsync(email, cartItemId);
        return Ok("Item removed");
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout()
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        await _cartRepository.CheckoutAsync(email);
        return Ok("Checkout complete");
    }

    [HttpDelete("clearCart")]
    public async Task<IActionResult> ClearCart()
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        await _cartRepository.ClearCartAsync(email);
        return Ok("Cart cleared");
    }

    [HttpPut("cartItemCount/{cartItemId}")]
    public async Task<IActionResult> UpdateCartItemCount(Guid cartItemId, [FromBody] int count)
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        if (count <= 0) return BadRequest("Quantity must be greater than zero");

        await _cartRepository.UpdateCartItemQuantityAsync(email, cartItemId, count);
        return Ok("Item quantity updated");
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] OrderDto dto)
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        dto.Email = email;
        
        var orderId = await _cartRepository.CreateOrderAsync(dto);

        dto.Id = orderId;

        var emailModel = new EmailModel(email, "Order Confirmation!!", EmailBody.OrderConfirmationBody(dto));
        await _emailService.SendEmailAsync(emailModel);

        return Ok(new { OrderId = orderId });
    }

    [HttpGet("Order")]
    public async Task<IActionResult> ConfirmOrder([FromQuery] Guid orderId)
    {
       // var email = GetUserEmail();
       // if (email == null) return Unauthorized("Invalid token");

        var items = await _cartRepository.GetOrderAsync(orderId);
       
        return Ok(items);
    }

    [HttpGet("Order_list")]
    public async Task<IActionResult> OrderList()
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        var items = await _cartRepository.GetOrdersListAsync(email);

        return Ok(items);
    }

    [HttpGet("OrderAdmin")]
    public async Task<IActionResult> Orders()
    {
       // var email = GetUserEmail();
       // if (email == null) return Unauthorized("Invalid token");

        var items = await _cartRepository.Orders();

        return Ok(items);
    }

    [HttpPost("UpdateStatus")]
    public async Task<IActionResult> UpdateRole([FromQuery] Guid orderId, [FromQuery] string status)
    {
        if (string.IsNullOrWhiteSpace(status) || string.IsNullOrWhiteSpace(orderId.ToString()))
        {
            return BadRequest(new { message = "Invalid entries provided." });
        }

        var result = await _cartRepository.UpdateOrderStatusAsync(orderId, status);

        if (result)
        {
            return Ok(new { message = "Status updated." });
        }
        return BadRequest(new { message = "Failed to update status." });
    }

    [HttpDelete("Order/delete")]
    public async Task<IActionResult> DeleteOrder([FromQuery] Guid OrderId)
    {
        var email = GetUserEmail();
        if (email == null) return Unauthorized("Invalid token");

        await _cartRepository.DeleteOrderAsync(email, OrderId);
        return Ok("Item removed");
    }
}
