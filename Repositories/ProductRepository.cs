using API_CRAFTISTIC.DBContext;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace API_CRAFTISTIC.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly craftisticDB _context;
        private readonly IWebHostEnvironment _env;

        public ProductRepository(craftisticDB context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Get all products with associated categories, using ProductDto
        public async Task<IEnumerable<ProductDto>> GetProductsAsync()
        {
            return await _context.Products.Include(p => p.Category)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    ImagePath = p.ImagePath
                })
                .ToListAsync();
        }

        // Get a single product by ID with associated category, using ProductDto
        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    ImagePath = p.ImagePath,
                    ImagePath1 = p.ImagePath1,
                    ImagePath2 = p.ImagePath2,
                    Description = p.Description
                })
                .FirstOrDefaultAsync();
        }

        // Create a new product using CreateProductDto
        public async Task CreateProductAsync(CreateProductDto productDto)
        {
           
                var product = new Product
            {
                ProductName = productDto.ProductName,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId,
                Description = productDto.Description,
                ImagePath = await SaveImageAsync(productDto.ImageFile), // Save the image and get the path
                ImagePath1 = await SaveImageAsync(productDto.ImageFile1), // Save the image and get the path
                ImagePath2 = await SaveImageAsync(productDto.ImageFile2) // Save the image and get the path
                };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

        }

        // Update an existing product using UpdateProductDto
        public async Task UpdateProductAsync(int id, UpdateProductDto productDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                product.ProductName = productDto.ProductName;
                product.Price = productDto.Price;
                product.CategoryId = productDto.CategoryId;

                // Update the image if provided
                if (productDto.ImageFile != null)
                {
                    product.ImagePath = await SaveImageAsync(productDto.ImageFile);
                }

                _context.Products.Update(product);
                await _context.SaveChangesAsync();
            }
        }

        // Delete a product by ID
        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {

                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    DeleteImage(product.ImagePath);
                    if (!string.IsNullOrEmpty(product.ImagePath1)) DeleteImage(product.ImagePath1);
                    if (!string.IsNullOrEmpty(product.ImagePath2)) DeleteImage(product.ImagePath2);
                }
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

       


        // Remove a cart item by ID
        public async Task RemoveCartItemAsync(Guid id)
        {
            var catItem = await _context.CartItems.FindAsync(id);
            if (catItem != null)
            {
                _context.CartItems.Remove(catItem);
                await _context.SaveChangesAsync();
            }
        }

        // Update an existing product using UpdateProductDto
        public async Task UpdateCartItemAsync(Guid id, int count)
        {
            var cartItm = await _context.CartItems.FindAsync(id);
            if (cartItm != null)
            {
                cartItm.Quantity = count;

                _context.CartItems.Update(cartItm);
                await _context.SaveChangesAsync();
            }
        }

        // Save the image to the server and return its path
        public async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/{uniqueFileName}";
        }

        // Delete an image from the server
        private void DeleteImage(string imagePath)
        {
            var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
