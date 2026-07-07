using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Models.DTO;
using API_CRAFTISTIC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API_CRAFTISTIC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repository;

        public CategoryController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _repository.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _repository.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategory([FromForm] CreateCategoryDto dto)
        {
            //var imagePath = dto.ImageFile != null ? await _repository.SaveCategoryImageAsync(dto.ImageFile) : null;

            // var category = new Category
            // {
               // Name = dto.Name,
              //  ImagePath = imagePath
            // };

            await _repository.CreateCategoryAsync(dto);
            return Ok(dto);
        }
     


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromForm] UpdateCategoryDto dto, IFormFile imageFile)
        {
            var existingCategory = await _repository.GetCategoryByIdAsync(id);
            if (existingCategory == null) return NotFound();

            existingCategory.Name = dto.Name;

            if (imageFile != null)
            {
                _repository.DeleteImage(existingCategory.ImagePath);
                existingCategory.ImagePath = await _repository.SaveCategoryImageAsync(imageFile);
            }

            await _repository.UpdateCategoryAsync(existingCategory);
            return Ok(existingCategory);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _repository.DeleteCategoryAsync(id);
            return Ok();
        }
    }
}
