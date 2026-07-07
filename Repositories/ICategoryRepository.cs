using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;

namespace API_CRAFTISTIC.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(CreateCategoryDto cat);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
        Task<string> SaveCategoryImageAsync(IFormFile file);
        void DeleteImage(string imagePath);
    }
}
