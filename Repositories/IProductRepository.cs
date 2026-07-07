using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CRAFTISTIC.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductDto>> GetProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task CreateProductAsync(CreateProductDto product);
        Task UpdateProductAsync(int id, UpdateProductDto product);
        Task DeleteProductAsync(int id);
        Task RemoveCartItemAsync(Guid id);
        Task<string> SaveImageAsync(IFormFile file);
    }
}
