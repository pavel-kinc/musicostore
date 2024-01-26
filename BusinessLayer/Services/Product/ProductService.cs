using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Mapper;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BusinessLayer.Services
{
    public class ProductService : BaseService, IProductService
    {
        private readonly SeminarDbContext _dbContext;

        public ProductService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<ProductDetailDTO?> GetProductAsync(int productId, bool hideUnpublished = false)
        {
            var product = await GetProductById(productId);

            if (product == null)
            {
                return null;
            }

            return MapToDetailProduct(product);
        }

        public async Task<(IList<ProductSummaryDTO>, int totalCount)> GetProductsAsync(int page = 1,
            int pageSize = 10, int[]? productIds = null, bool hideUnpublished = false)
        {
            IQueryable<Product> query = _dbContext.Products
                .Where(a => !hideUnpublished || a.IsPublished);

            if (productIds != null && productIds.Any())
            {
                query = query
                    .Where(a => productIds.Contains(a.Id));
            }

            int totalCount = await query.CountAsync();

            // Get the paginated list of posts
            var products = await query
                .Where(a => productIds==null || productIds.Contains(a.Id))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => MapToSummaryProduct(a)).ToListAsync();

            return (products.Adapt<IList<ProductSummaryDTO>>(), totalCount);
        }

        public async Task<(List<ProductSummaryDTO>, int totalCount)> GetProductsParamsAsync(
            string? name = null, string? description = null,
            double? lowerPrice = null, double? upperPrice = null,
            List<string>? category = null, List<string>? manufacturer = null, bool hideUnpublished = false,
            int page = 1, int pageSize = 10, int[]? productIds = null)
        {
            var query = BuildQuery(name, description, lowerPrice, upperPrice, category, manufacturer, productIds, hideUnpublished);

            int totalCount = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => MapToSummaryProduct(a)).ToListAsync();
            
            return (products, totalCount);
        }

        public async Task<List<ProductSummaryDTO>> GetProductsByIdsParamsAsync(
            int? categoryId, int? manufacturerId, bool hideUnpublished = false)
        {
            IQueryable<Product> query = _dbContext.Products
                .Include(a => a.Categories)
                .Include(a => a.Manufacturer)
                .Where(a => !hideUnpublished || a.IsPublished);

            if(categoryId != null)
            {
                query = query.Where(a => a.Categories!.Any(c => c.Id == categoryId));
            }

            if (manufacturerId != null)
            {
                query = query.Where(a => a.Manufacturer != null && a.Manufacturer.Id == manufacturerId);
            }
            var products = await query.Select(a => MapToSummaryProduct(a)).ToListAsync();
            return products;
        }

        public async Task<(ProductDetailDTO?, ResponseEnum)> CreateProductAsync(ProductDTO productDTO)
        {
            if (await ManufacturerValidAsync(productDTO) == false
                || await CategoryValidAsync(productDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            var categories = productDTO.CategoryIds != null
                ? await _dbContext.Categories.Where(c => productDTO.CategoryIds.Contains(c.Id)).ToListAsync()
                : new List<Category>();

            if(productDTO.PrimaryCategoryId != null && (productDTO.PrimaryCategoryId < 0 || productDTO.PrimaryCategoryId >= categories.Count))
            {
                return (null, ResponseEnum.Invalid);
            }

            var product = productDTO.MapToProductEntity(null, categories);

            if (product == null)
            {
                return (null, ResponseEnum.BadRequest);
            }

            _dbContext.Products
                .Add(product);

            await _dbContext.SaveChangesAsync();

            return (MapToDetailProduct(product), ResponseEnum.Ok);
        }

        public async Task<(ProductDetailDTO?, ResponseEnum)> UpdateProductAsync(int id, ProductDTO productDTO)
        {
            var entity = await GetProductById(id);
            if (entity == null)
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

            if (entity.Categories != null)
            {
                entity.Categories.Clear();
            }

            var categories = productDTO.CategoryIds != null
                ? await _dbContext.Categories.Where(c => productDTO.CategoryIds.Contains(c.Id)).ToListAsync()
                : new List<Category>();

            if (productDTO.PrimaryCategoryId != null && (productDTO.PrimaryCategoryId < 0 || productDTO.PrimaryCategoryId >= categories.Count))
            {
                return (null, ResponseEnum.Invalid);
            }

            var product = productDTO.MapToProductEntity(entity, categories);

            if (product == null)
            {
                return (null, ResponseEnum.BadRequest);
            }

            _dbContext.Products
                .Update(product);

            await _dbContext.SaveChangesAsync();

            return (MapToDetailProduct(product), ResponseEnum.Ok);
        }

        public async Task<ResponseEnum> UpdateProductStockAsync(int productId, int lowerStockBy)
        {
            var product = await GetProductById(productId);

            if (product == null)
            {
                return ResponseEnum.BadRequest;
            }

            product.Stock -= lowerStockBy;
            if (product.Stock < 0)
            {
                product.Stock = 0;
            }

            _dbContext.Products
                .Update(product);

            await _dbContext.SaveChangesAsync();

            return ResponseEnum.Ok;
        }

        public async Task<ResponseEnum> PublishProductAsync(int id, bool publish)
        {
            var entity = await GetProductById(id);
            if (entity == null)
            {
                return (ResponseEnum.NotFound);
            }

            entity.IsPublished = publish;

            _dbContext.Products
                .Update(entity);

            await _dbContext.SaveChangesAsync();

            return (ResponseEnum.Ok);
        }

        public async Task<ResponseEnum> DeleteProductByIdAsync(int productId)
        {
            var product = await GetProductById(productId);

            if (product == null)
            {
                return ResponseEnum.NotFound;
            }

            if (await _dbContext.Orders.AnyAsync(o => o.OrderProducts!.Any(op => op.ProductId == productId)))
            {
                return ResponseEnum.BadRequest;
            }

            //must be here because of FK constraint
            product.Categories?.Clear();

            _dbContext.Products
                .Remove(product);

            await _dbContext.SaveChangesAsync();
            return ResponseEnum.Ok;
        }

        private async Task<Product?> GetProductById(int id, bool hideUnpublished = false)
        {
            return await _dbContext.Products
                .Where(x => x.Id == id)
                .Where(a => !hideUnpublished || a.IsPublished)
                .Include(x => x.Categories)
                .Include(x => x.Manufacturer)
                .FirstOrDefaultAsync();
        }

        private IQueryable<Product> BuildQuery(string? name, string? description, double? lower, double? upper,
            List<string>? category, List<string>? manufacturer, int[]? productIds, bool hideUnpublished)
        {
            IQueryable<Product> query = _dbContext.Products
                .Where(a => !hideUnpublished || a.IsPublished)
                .Include(a => a.Categories)
                .Include(a => a.Manufacturer);

            if (productIds != null && productIds.Any())
            {
                query = query
                    .Where(a => productIds.Contains(a.Id));
            }

            if (name is not null)
            {
                query = query.Where(a => a.Name.ToLower().Contains(name.ToLower()));
            }

            if (description is not null)
            {
                query = query.Where(a =>
                    a.Description != null && a.Description.ToLower().Contains(description.ToLower()));
            }

            if (lower != null)
            {
                query = query.Where(a => a.Price >= lower);
            }

            if (upper is not null)
            {
                query = query.Where(a => a.Price <= upper);
            }

            if (category is not null && category.Any())
            {
                //null check here resolves in error
                query = query.Where(a => a.Categories!.Any(c => category.Contains(c.Name)));
            }

            if (manufacturer is not null && manufacturer.Any())
            {
                query = query.Where(a =>
                    a.Manufacturer != null && manufacturer.Contains(a.Manufacturer.Name));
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

        public async Task<List<ProductDetailDTO>> GetProductsByNameAsync(string productName, int resultLimit)
        {
            productName = productName.ToLower().Trim();

            return await _dbContext.Products
                .Where(a => a.IsPublished && a.Name.ToLower().Contains(productName))
                .Select(a => MapToDetailProduct(a))
                .Take(resultLimit)
                .ToListAsync();
        }
    }
}