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
    public class ProductController : ControllerBase
    {
        private readonly SeminarDbContext _dbContext;

        public ProductController(SeminarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetProductList()
        {
            var product = await _dbContext.Products
                .Include(a => a.ProductCategories)
                .Include(a => a.Manufacturer)
                .Select(a => MapToDetailModel(a))
                .ToListAsync();

            if (product == null)
            {
                return BadRequest("No Products were found.");
            }

            return Ok(product);
        }

        [HttpGet]
        [Route("fetchByParams")]
        public async Task<IActionResult> GetProductListByParams(string? name, string? description, double? lower, double? upper, string? category, string? manufacturer)
        {
            IQueryable<Product> query =_dbContext.Products
                .Include(a => a.ProductCategories)
                .Include(a => a.Manufacturer);
                //.Where(a => a.Price >= 0); // without this -> exception (probably some type error?)

            if (name is not null)
            {
                query = query.Where(a => a.Name.ToLower().Contains(name.ToLower()));
            }

            if (description is not null)
            {
                var words = description.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                //DAL does not have description yet
                //Where(a => a.Description.Contains(description, StringComparison.OrdinalIgnoreCase));
                //Description needs to have all the words given in param "description"
                //query = query.Where(a => words.All(word => a.Description.ToLower().Contains(word.ToLower())));
            }

            if (lower != null)
            {
                query = query.Where(a => a.Price >= lower);
            }

            if (upper is not null)
            {
                query = query.Where(a => a.Price <= upper);
            }

            if (category is not null)
            {
                query = query.Where(a => a.ProductCategories.Any(c => c.Name.ToLower().Contains(category.ToLower())));
            }

            if (manufacturer is not null)
            {
                query = query.Where(a => a.Manufacturer.Name.ToLower().Contains(manufacturer.ToLower()));
            }

            var products = await query.Select(a => MapToDetailModel(a)).ToListAsync();

            if (products == null)
            {
                return BadRequest("No Products were found.");
            }

            return Ok(products);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _dbContext.Products
                .AsNoTracking()
                .Include(a => a.ProductCategories)
                .Include(a => a.Manufacturer)
                .Where(a => a.Id == id)
                .Select(a => MapToDetailModel(a))
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return BadRequest("No Product was found.");
            }

            return Ok(product);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateProduct(ProductModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = await _dbContext.Manufacturers
                .Where(a => a.Id == model.ManufacturerId)
                .FirstOrDefaultAsync();

            if (await ManufacturerValidAsync(model) == false)
            {
                return BadRequest($"Manufacturer not found: {model.ManufacturerId} id does not exist");
            }

            if (await CategoryValidAsync(model) == false)
            {
                return BadRequest($"Category not found: {model.ProductCategoryIds} ids do not exist");
            }

            var product = new Product()
            {
                Name = model.Name,
                Price = model.Price,
                Stock = model.Stock,
                ProductCategoryId = model.ProductCategoryIds,
                ManufacturerId = model.ManufacturerId,
            };

            _dbContext.Products
                .Add(product);

            await _dbContext.SaveChangesAsync();

            return Ok(product);
        }


        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateProduct(int id, ProductModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await GetProductById(id);

            if (product == null)
            {
                return BadRequest("No Product was found.");
            }

            var manufacturer = await _dbContext.Manufacturers
                .Where(a => a.Id == model.ManufacturerId)
                .FirstOrDefaultAsync();

            if (await ManufacturerValidAsync(model) == false)
            {
                return BadRequest($"Manufacturer not found: {model.ManufacturerId} id does not exist");
            }

            if (await CategoryValidAsync(model) == false)
            {
                return BadRequest($"Category not found: {model.ProductCategoryIds} id does not exist");
            }

            // map the model to the entity
            product.Name = model.Name;

            _dbContext.Products
                .Update(product);

            await _dbContext.SaveChangesAsync();

            return Ok(product);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await GetProductById(id);

            if (product == null)
            {
                return BadRequest("No Product was found.");
            }

            _dbContext.Products
                .Remove(product);

            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        private async Task<Product?> GetProductById(int id)
        {
            return await _dbContext.Products
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        private static ProductDetailModel? MapToDetailModel(Product a)
        {
            if (a.ProductCategories == null || a.Manufacturer == null)
            {
                return null;
            }
            return new ProductDetailModel
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                ProductCategoryId = a.ProductCategoryId,// change in DAL to not nullable
                ProductCategoryName = a.ProductCategories.Select(pc => pc.Name).ToList(),
                ManufacturerId = a.Manufacturer.Id,
                ManufacturerName = a.Manufacturer.Name,
            };
        }

        private async Task<bool> ManufacturerValidAsync(ProductModel model)
        {
            var manufacturer = await _dbContext.Manufacturers
                .Where(a => a.Id == model.ManufacturerId)
                .FirstOrDefaultAsync();

            if (manufacturer == null)
            {
                return false;
            }
            return true;
        }


        private async Task<bool> CategoryValidAsync(ProductModel model)
        {
            if(model.ProductCategoryIds == null)
            {
                return false;
            }
            var allIdsExist = await _dbContext.Categories
                .Select(category => category.Id)
                .AllAsync(id => model.ProductCategoryIds.Contains(id));

            return allIdsExist;
        }
    }
}
