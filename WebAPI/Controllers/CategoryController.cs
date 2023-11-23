using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using WebAPI.Models;
using static WebAPI.Helpers.DTOMapper;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly SeminarDbContext _dbContext;

        public CategoryController(SeminarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetCategoryList()
        {
            //if this is too slow, just select needed columns
            var categories = await _dbContext.Categories
                .Select(a => MapToCategory(a))
                .ToListAsync();
                
            if (categories == null)
            {
                return NotFound("No Category was found.");
            }

            return Ok(categories);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await GetCategoryById(id);

            if (category == null)
            {
                return NotFound("No Category was found.");
            }

            return Ok(MapToCategory(category));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateCategory(CategoryDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = new Category()
            {
                Name = model.Name,
            };

            _dbContext.Categories
                .Add(category);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToCategory(category));
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await GetCategoryById(id);

            if (category == null)
            {
                return NotFound("No Category was found.");
            }

            category.Name = model.Name;

            _dbContext.Categories
                .Update(category);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToCategory(category));
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await GetCategoryById(id);

            if (category == null)
            {
                return NotFound("No Category was found.");
            }

            if (await _dbContext.Products.AnyAsync(o => o.Categories!.Contains(category)))
            {
                return BadRequest("Category cannot be deleted, reference in Product exists.");
            }

            _dbContext.Categories
                .Remove(category);

            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        private async Task<Category?> GetCategoryById(int id)
        {
            return await _dbContext.Categories
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }
    }
}
