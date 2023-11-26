using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public class CategoryService : BaseService, ICategoryService
    {
        private readonly SeminarDbContext _dbContext;
        public CategoryService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<CategoryDTO?> GetCategoryAsync(int categoryId)
        {

            var category = await GetCategoryById(categoryId);

            if (category == null)
            {
                return null;
            }

            return MapToCategory(category);

        }

        public async Task<List<CategoryDTO>> GetCategoriesAsync(int[]? categoryIds = null)
        {

            IQueryable<Category> query = _dbContext.Categories;
            if (categoryIds != null)
            {
                query = query.Where(a => categoryIds.Contains(a.Id));
            }
            var categories = await query
                .Select(a => MapToCategory(a))
                .ToListAsync();
            return categories;
        }

        public async Task<CategoryDTO?> CreateCategoryAsync(CategoryDTO categoryDTO)
        {
            var category = categoryDTO.MapToCategoryEntity(true);

            if (category == null)
            {
                return null;
            }
            _dbContext.Categories
                .Add(category);

            await _dbContext.SaveChangesAsync();

            return MapToCategory(category);
        }

        public async Task<CategoryDTO?> UpdateCategoryAsync(CategoryDTO categoryDTO)
        {
            if(categoryDTO.Id == null)
            {
                return null;
            }
            if (await GetCategoryById((int)categoryDTO.Id) == null)
            {
                return null;
            }

            var category = categoryDTO.MapToCategoryEntity(false);
            if (category == null)
            {
                return null;
            }
            _dbContext.Categories
                .Update(category);

            await _dbContext.SaveChangesAsync();

            return MapToCategory(category);
        }

        public async Task<ResponseEnum> DeleteCategoryByIdAsync(int categoryId)
        {
            var category = await GetCategoryById(categoryId);

            if (category == null)
            {
                return ResponseEnum.NotFound;
            }

            if (await _dbContext.Products.AnyAsync(o => o.Categories!.Contains(category)))
            {
                return ResponseEnum.BadRequest;
            }

            _dbContext.Categories
                .Remove(category);

            await _dbContext.SaveChangesAsync();
            return ResponseEnum.Ok;
        }
        private async Task<Category?> GetCategoryById(int id)
        {
            return await _dbContext.Categories
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }
    }
    
}
