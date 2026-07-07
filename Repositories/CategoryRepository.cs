using API_CRAFTISTIC.DBContext;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.Repositories;
using Microsoft.EntityFrameworkCore;

public class CategoryRepository : ICategoryRepository
{
    private readonly craftisticDB _context;
    private readonly IWebHostEnvironment _env;

    public CategoryRepository(craftisticDB context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();
    }

    public async Task<Category> GetCategoryByIdAsync(int id)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
    }

    public async Task CreateCategoryAsync(CreateCategoryDto cat)
    {
        var category = new Category
        {
            Name = cat.CategoryName,          
            ImagePath = await SaveCategoryImageAsync(cat.ImageFile) // Save the image and get the path
        };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            if (!string.IsNullOrEmpty(category.ImagePath))
            {
                DeleteImage(category.ImagePath);
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<string> SaveCategoryImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return null;

        var uploadsFolder = Path.Combine(_env.WebRootPath, "category-images");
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

        return $"/category-images/{uniqueFileName}";
    }

    // Delete an image from the server
    public void DeleteImage(string imagePath)
    {
        var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
