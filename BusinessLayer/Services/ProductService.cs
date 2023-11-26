using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;
using BusinessLayer.Helpers;
using BusinessLayer.Mapper;

namespace BusinessLayer.Services
{
    public class ProductService : BaseService, IProductService
    {
        private readonly SeminarDbContext _dbContext;
        public ProductService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<ProductDetailDTO?> GetProductAsync(int productId)
        {

            var product = await GetProductById(productId);

            if (product == null)
            {
                return null;
            }

            return MapToDetailProduct(product);

        }

        public async Task<List<ProductDetailDTO>> GetProductsAsync(int[]? productIds = null)
        {

            IQueryable<Product> query = _dbContext.Products;
            if (productIds != null)
            {
                query = query.Where(a => productIds.Contains(a.Id));
            }
            var products = await query
                .Where(a => a.IsPublished)
                .Select(a => MapToDetailProduct(a))
                .ToListAsync();
            return products;
        }

        public async Task<List<ProductDetailDTO>> GetProductsParamsAsync(
            string? name, string? description,
            double? lowerPrice, double? upperPrice,
            string? category, string? manufacturer)
        {

            var query = BuildQuery(name, description, lowerPrice, upperPrice, category, manufacturer);
            var products = await query
                .Where(a => a.IsPublished == true)
                .Select(a => MapToDetailProduct(a)).ToListAsync();
            return products;
        }

        public async Task<(ProductDetailDTO?, ResponseEnum)> CreateProductAsync(ProductDTO productDTO)
        {
            if (await ManufacturerValidAsync(productDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            if (await CategoryValidAsync(productDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            var product = productDTO.MapToProductEntity(null);

            if (product == null)
            {
                return (null, ResponseEnum.BadRequest);
            }

            //in DTO we have only IDs of categories, in DTOs/Mappers should not be dbcontext
            product.Categories = productDTO.CategoryIds != null ? await _dbContext.Categories.Where(c => productDTO.CategoryIds.Contains(c.Id)).ToListAsync() : new List<Category>();

            _dbContext.Products
                .Add(product);

            await _dbContext.SaveChangesAsync();

            return (MapToDetailProduct(product), ResponseEnum.Ok);
        }

        public async Task<(ProductDetailDTO?, ResponseEnum)> UpdateProductAsync(int id, ProductDTO productDTO)
        {
            var product = await GetProductById(id);

            if (product == null)
            {
                return (null, ResponseEnum.NotFound);
            }
            if (await ManufacturerValidAsync(productDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            if (await CategoryValidAsync(productDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            //var product = productDTO.MapToProductEntity(id);
            if (product == null)
            {
                return (null, ResponseEnum.BadRequest);
            }
            if (product.Categories != null)
            {
                product.Categories.Clear();
            }
            // this is entity to entity, it does not work like category or manufacturer currently
            product.Name = productDTO.Name;
            product.Price = productDTO.Price;
            product.Stock = productDTO.Stock;
            product.IsPublished = productDTO.IsPublished;
            product.Description = productDTO.Description;
            product.Categories = productDTO.CategoryIds != null ? await _dbContext.Categories.Where(c => productDTO.CategoryIds.Contains(c.Id)).ToListAsync() : new List<Category>();
            product.ManufacturerId = productDTO.ManufacturerId;

            _dbContext.Products
                .Update(product);

            await _dbContext.SaveChangesAsync();

            return (MapToDetailProduct(product), ResponseEnum.Ok);
        }

        public async Task<ResponseEnum> DeleteProductByIdAsync(int productId)
        {
            var product = await _dbContext.Products
                .AsNoTracking()
                .Where(x => x.Id == productId)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return ResponseEnum.NotFound;
            }

            if (await _dbContext.Orders.AnyAsync(o => o.Products!.Contains(product)))
            {
                return ResponseEnum.BadRequest;
            }

            _dbContext.Products
                .Remove(product);

            await _dbContext.SaveChangesAsync();
            return ResponseEnum.Ok;
        }
        private async Task<Product?> GetProductById(int id)
        {
            return await _dbContext.Products
                .Where(x => x.Id == id)
                .Where(x => x.IsPublished)
                .Include(x => x.Categories)
                .Include(x => x.Manufacturer)
                .FirstOrDefaultAsync();
        }

        private IQueryable<Product> BuildQuery(string? name, string? description, double? lower, double? upper, string? category, string? manufacturer)
        {
            IQueryable<Product> query = _dbContext.Products
                .Include(a => a.Categories)
                .Include(a => a.Manufacturer);

            if (name is not null)
            {
                query = query.Where(a => a.Name.ToLower().Contains(name.ToLower()));
            }

            if (description is not null)
            {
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
                query = query.Where(a => a.Categories!.Any(c => c.Name.ToLower().Contains(category.ToLower())));
            }

            if (manufacturer is not null)
            {
                query = query.Where(a => a.Manufacturer != null && a.Manufacturer.Name.ToLower().Contains(manufacturer.ToLower()));
            }
            return query;
        }

        private async Task<bool> ManufacturerValidAsync(ProductDTO model)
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


        private async Task<bool> CategoryValidAsync(ProductDTO model)
        {
            if (model.CategoryIds == null)
            {
                return false;
            }
            var allIds = await _dbContext.Categories
                .Select(category => category.Id).ToListAsync();

            foreach (var id in model.CategoryIds)
            {
                if (!allIds.Contains(id))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
