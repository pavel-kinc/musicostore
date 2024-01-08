using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;
using BusinessLayer.Helpers;
using System.Linq;

namespace BusinessLayer.Services
{
    public class CategoryService : BaseService, ICategoryService
    {
        private readonly SeminarDbContext _dbContext;

        public CategoryService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<CategoryDetailDTO?> GetCategoryAsync(int categoryId, bool hideUnpublished = false)
        {
            var category = await GetCategoryById(categoryId, hideUnpublished);

            if (category == null)
            {
                return null;
            }

            return MapToDetailCategory(category);
        }

        public async Task<List<CategoryDTO>> GetCategoriesAsync(int[]? categoryIds = null)
        {
            IQueryable<Category> query = _dbContext.Categories;
            var categories = await query
                .Where(a => categoryIds == null || categoryIds.Contains(a.Id))
                .Select(a => MapToCategory(a))
                .ToListAsync();
            return categories;
        }

        public async Task<CategoryDTO?> CreateCategoryAsync(CategoryRequestDTO categoryDTO)
        {
            var category = categoryDTO.MapToCategoryEntity(null);

            if (category == null)
            {
                return null;
            }

            _dbContext.Categories
                .Add(category);

            await _dbContext.SaveChangesAsync();

            return MapToCategory(category);
        }

        public async Task<CategoryDTO?> UpdateCategoryAsync(int id, CategoryRequestDTO categoryDTO)
        {
            var result = await _dbContext.Categories
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (result == null)
            {
                return null;
            }

            result.Name = categoryDTO.Name;

            await _dbContext.SaveChangesAsync();

            return MapToCategory(result);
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

        private async Task<Category?> GetCategoryById(int id, bool hideUnpublished = false)
        {
            return await _dbContext.Categories
                .Include(a => a.Products!.Where(p => !hideUnpublished || p.IsPublished))
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<CategoryDTO>> GetCategoriesByNameAsync(string categoryName, int resultLimit)
        {
            categoryName = categoryName.ToLower().Trim();

            return await _dbContext.Categories
                .Where(x => x.Name.ToLower().Contains(categoryName))
                .Select(x => MapToCategory(x))
                .Take(resultLimit)
                .ToListAsync();
        }
    }
}