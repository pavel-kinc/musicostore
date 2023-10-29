using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using WebAPI.Models;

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
            //or select only needed columns into new object
            var categories = await _dbContext.Categories
                //Include doesnt have to be here
                .Include(a=>a.Products)
                .ToListAsync();
                

            if (categories == null)
            {
                return BadRequest("No Category was found.");
            }

            return Ok(categories.Select(c => new
            {
                Name = c.Name,
                Products = c.Products?.Select(p => new
                {
                    ProductName = p.Name,
                }),
            }));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await GetCategoryById(id);

            if (category == null)
            {
                return BadRequest("No Category was found.");
            }

            return Ok(MapToDTO(category));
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

            return Ok(category);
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
                return BadRequest("No Category was found.");
            }

            // map the model to the entity
            category.Name = model.Name;

            _dbContext.Categories
                .Update(category);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToDTO(category));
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
                return BadRequest("No Category was found.");
            }

            if (_dbContext.Products.AsEnumerable().Any(o => o.Categories != null && o.Categories.Contains(category)))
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
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        private static CategoryDTO MapToDTO(Category a)
        {
            return new CategoryDTO
            {
                Name = a.Name,
            };
        }
    }
}
