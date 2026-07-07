using API_CRAFTISTIC.DBContext;
using API_CRAFTISTIC.Helpers;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.UtilityService;
using MailKit.Search;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace API_CRAFTISTIC.Repositories;

public class CartRepository : ICartRepository
{
    private readonly craftisticDB _context;
    private readonly IEmailService _emailService;


    public CartRepository(craftisticDB context, IEmailService emailService)
    {
        _context = context;
        this._emailService = emailService;
    }

    public async Task AddToCartAsync(string mailId, int productId, int quantity, string imageUrl)
    {
        // Step 1: Check for existing cart
        var cart = await _context.Carts.FirstOrDefaultAsync(c => c.EmailId == mailId);

        // Step 2: Create new cart if none exists
        if (cart == null)
        {
            cart = new Cart { EmailId = mailId };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync(); // Save to get CartId
        }

        // Step 3: Add item to cart
        var existing = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.MailId == mailId && ci.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            _context.CartItems.Add(new CartItem
            {
                CartId = cart.CartId,
                MailId = mailId,
                ProductId = productId,
                Quantity = quantity,
                ImageUrl = imageUrl
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(string mailId, Guid cartItemId)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.MailId == mailId && ci.CartItemId == cartItemId);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<CartItemDto>> GetCartItemsAsync(string mailId)
    {
        return await _context.CartItems
            .Where(ci => ci.MailId == mailId)
            .Include(ci => ci.Product)
            .Select(ci => new CartItemDto
            {
                Id = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.ProductName,
                Price = ci.Product.Price,
                Quantity = ci.Quantity,
                ImageUrl = ci.ImageUrl
            })
            .ToListAsync();
    }

    public async Task<OrderDto> GetOrderAsync(Guid orderId)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(or => or.OrderId == orderId);
        
        if (order == null)
            return null;

        var items = await _context.OrderItems
            .Where(it => it.OrderId == orderId)
            .Select(it => new OrderItem
            {
                Name = it.Name,
                Quantity = it.Quantity,
                PriceAtPurchase = it.PriceAtPurchase,
                ImageUrl = it.ImageUrl
            })
            .ToListAsync();

        return new OrderDto
        {
            Id = order.OrderId,
            OrderedAt = order.OrderedAt,
            Address = order.Address,
            TotalAmount = order.TotalAmount,
            OrderType = order.OrderType,
            Items = items
        };
    }

    public async Task<List<OrderDto>> GetOrdersListAsync(string mailId)
    {
        var orderList = await _context.Orders
                        .Where(or => or.Email == mailId)
                        .ToListAsync();

        if (orderList == null)
            return null;

        var results = new List<OrderDto>();

        foreach( var order in orderList)
        { 
           var itemsList = await _context.OrderItems
            .Where(it => it.OrderId == order.OrderId)
            .Select(it => new OrderItem
            {
                Name = it.Name,
                Quantity = it.Quantity,
                PriceAtPurchase = it.PriceAtPurchase,
                ImageUrl = it.ImageUrl
            })
            .ToListAsync();

            var orderData = new OrderDto
            {
                Id = order.OrderId,
                OrderedAt = order.OrderedAt,
                Address = order.Address,
                TotalAmount = order.TotalAmount,
                OrderType = order.OrderType,
                Status = order.Status,
                Items = itemsList
            };
            results.Add(orderData);
        }
        return  results;
    }


    public async Task<decimal> GetCartTotalAsync(string mailId)
    {
        return await _context.CartItems
            .Where(ci => ci.MailId == mailId)
            .Include(ci => ci.Product)
            .SumAsync(ci => ci.Product.Price * ci.Quantity);
    }

    public async Task CheckoutAsync(string mailId)
    {
        var items = await _context.CartItems
            .Where(ci => ci.MailId == mailId)
            .ToListAsync();

        if (items.Any())
        {
            // Optional: Create an Order entity here
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ClearCartAsync(string mailId)
    {
        var items = await _context.CartItems
            .Where(ci => ci.MailId == mailId)
            .ToListAsync();

        if (items.Any())
        {
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
    public async Task UpdateCartItemQuantityAsync(string mailId, Guid cartItemId, int count)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.MailId == mailId && ci.CartItemId == cartItemId);

        if (item != null)
        {
            item.Quantity = count;
            await _context.SaveChangesAsync();
        }
    }
    public async Task<Guid> CreateOrderAsync(OrderDto dto)
    {
        var order = new Order
        {
            Email = dto.Email,
            TotalAmount = dto.TotalAmount,
            Address = dto.Address,
            Status = dto.Status,
            OrderedAt = dto.OrderedAt,
            OrderType = dto.OrderType,
            User = dto.User
        };

        // Step 1: Save Order to get generated OrderId
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(); // Order.Id is now populated

        // Step 2: Add OrderItems using generated OrderId
        var orderItems = dto.Items.Select(item => new OrderItem
        {
            OrderId = order.OrderId, // Use generated ID
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            Name =  item.Name,
            PriceAtPurchase = item.PriceAtPurchase * item.Quantity,
            ImageUrl = item.ImageUrl
        });

        _context.OrderItems.AddRange(orderItems);
        await _context.SaveChangesAsync();

        dto.Id = order.OrderId;

        var adminList = _context.users
                 .Where(u => u.role == "admin")
                 .Select(u => u.email)
                 .ToList();
        foreach(var admin in adminList)
        {
            var emailModelAdmin = new EmailModel(admin, "Order Confirmation!!", EmailBody.AdminOrderNotificationBody(dto));
            await _emailService.SendEmailAsync(emailModelAdmin);
        }
        
        var emailModel = new EmailModel(order.Email, "Order Confirmation!!", EmailBody.OrderConfirmationBody(dto));
        await _emailService.SendEmailAsync(emailModel);

        return order.OrderId; // Return the generated OrderId
    }

    public async Task DeleteOrderAsync(string mailId, Guid orderId)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(ci => ci.Email == mailId && ci.OrderId == orderId);

        if (order != null)
        {
            var orderList = _context.OrderItems.Where(o => o.OrderId == orderId);

            _context.OrderItems.RemoveRange(orderList);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<AdminOrderDto>> Orders()
    {
        try
        {
            var orders = _context.Orders.OrderBy(o => o.OrderedAt).ToList();

            var result = orders.Select(o =>
                new AdminOrderDto
                {
                    Id = o.OrderId,
                    ClientName = o.Email,
                    OrderedAt = o.OrderedAt,
                    Status = o.Status,
                }).ToList(); 

            return result;
        }
        catch (Exception ex) {
            throw new Exception("Failed to load the orders.");
        }
    }

    public async Task<bool> UpdateOrderStatusAsync(Guid orderId, string status)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order != null)
        {
            order.Status = status;
            _context.Orders.Update(order);

            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}

