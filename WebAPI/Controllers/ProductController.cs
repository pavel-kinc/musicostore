using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;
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
                .Include(a => a.Categories)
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
                .Include(a => a.Categories)
                .Include(a => a.Manufacturer);
                //.Where(a => a.Price >= 0); // without this -> exception (probably some type error?)

            if (name is not null)
            {
                query = query.Where(a => a.Name.ToLower().Contains(name.ToLower()));
            }

            if (description is not null)
            {
                var words = description.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                //Where(a => a.Description.Contains(description, StringComparison.OrdinalIgnoreCase));
                //Description needs to have all the words given in param "description"
                //query = query.Where(a => a.Description != null && words.All(word => a.Description.ToLower().Contains(word.ToLower()))); //this query does not work
                query = query.Where(a => a.Description != null && a.Description.ToLower().Contains(description.ToLower()));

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
                //null check here resolves in error
                query = query.Where(a => a.Categories.Any(c => c.Name.ToLower().Contains(category.ToLower())));
            }

            if (manufacturer is not null)
            {
                query = query.Where(a => a.Manufacturer != null && a.Manufacturer.Name.ToLower().Contains(manufacturer.ToLower()));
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
                .Include(a => a.Categories)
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
                return BadRequest($"Category not found: {model.CategoryIds} ids do not exist");
            }

            var product = new Product()
            {
                Name = model.Name,
                Price = model.Price,
                Stock = model.Stock,
                Description = model.Description,
                Categories = model.CategoryIds != null ? _dbContext.Categories.Where(c => model.CategoryIds.Contains(c.Id)).ToList() : new List<Category>(),
                ManufacturerId = model.ManufacturerId,
            };

            _dbContext.Products
                .Add(product);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToDetailModel(product));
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
                return BadRequest($"Category not found: {model.CategoryIds} id does not exist");
            }
            if (product.Categories != null)
            {
                product.Categories.Clear();
            }
            //model.CategoryIds != null ? _dbContext.Categories.Where(c => model.CategoryIds.Contains(c.Id)).ToList() : 
            // map the model to the entity
            product.Name = model.Name;
            product.Price = model.Price;
            product.Stock = model.Stock;
            product.Description = model.Description;
            product.Categories = model.CategoryIds != null ? _dbContext.Categories.Where(c => model.CategoryIds.Contains(c.Id)).ToList() : new List<Category>(); ;
            product.ManufacturerId = model.ManufacturerId;

            _dbContext.Products
                .Update(product);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToDetailModel(product));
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

            //needs asEnumerable for null check
            if (_dbContext.Orders.AsEnumerable().Any(o => o.Products != null && o.Products.Contains(product)))
            {
                return BadRequest("Product cannot be deleted, reference in orders exists.");
            }

            if(product.Categories != null)
            {
                product.Categories.Clear();
            }
            
            _dbContext.Products
                .Remove(product);

            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        private async Task<Product?> GetProductById(int id)
        {
            return await _dbContext.Products
                //.Include(p => p.Categories)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        private static ProductDetailModel? MapToDetailModel(Product a)
        {
            if (a.Categories == null || a.Manufacturer == null)
            {
                return null;
            }
            return new ProductDetailModel
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                Description = a.Description,
                CategoryIds = a.Categories.Select(pc => pc.Id).ToList(),
                CategoryNames = a.Categories.Select(pc => pc.Name).ToList(),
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
            if(model.CategoryIds == null)
            {
                return false;
            }
            var allIds = await _dbContext.Categories
                .Select(category => category.Id).ToListAsync();

            foreach(var id in model.CategoryIds)
            {
                if(!allIds.Contains(id))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
