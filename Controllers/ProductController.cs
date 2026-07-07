using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_CRAFTISTIC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly ICartRepository _cartRepository;

        public ProductController(IProductRepository repository, IUserRepository userRepository, ICartRepository cartRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
            _cartRepository = cartRepository;
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _repository.GetProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductDto dto)
        {
            // Handle image saving inside repository, so just pass the DTO with image file attached
            await _repository.CreateProductAsync(dto);
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] UpdateProductDto dto)
        {
            // Pass the DTO and id to the repository for updating
            await _repository.UpdateProductAsync(id, dto);
            return Ok(dto);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _repository.DeleteProductAsync(id);
            return Ok();
        }

        // 🔍 Helper to extract user email from JWT
        private string GetUserId()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value;
        }

        // 🛒 Add item to cart
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartItemDto item)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized("Invalid token");

            await _cartRepository.AddToCartAsync(userId, item.ProductId, item.Quantity, item.ImageUrl);
            return Ok("Item added to cart");
        }

        // 📦 Get all cart items
        [HttpGet("items")]
        public async Task<IActionResult> GetCartItems()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized("Invalid token");

            var items = await _cartRepository.GetCartItemsAsync(userId);
            return Ok(items);
        }

        // 🧮 Get total price
        [HttpGet("total")]
        public async Task<IActionResult> GetCartTotal()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized("Invalid token");

            var total = await _cartRepository.GetCartTotalAsync(userId);
            return Ok(new { Total = total });
        }

        // ❌ Remove item from cart
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> RemoveFromCart(Guid cartItemId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized("Invalid token");

            await _cartRepository.RemoveFromCartAsync(userId, cartItemId);
            return Ok("Item removed");
        }

        // ✅ Checkout
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized("Invalid token");

            await _cartRepository.CheckoutAsync(userId);
            return Ok("Checkout complete");
        }


    }
}
