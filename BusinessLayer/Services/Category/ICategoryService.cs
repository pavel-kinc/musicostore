using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BusinessLayer.Services
{
    public interface ICategoryService : IBaseService
    {
        public Task<List<CategoryDTO>> GetCategoriesAsync(int[]? categoryIds = null);

        public Task<CategoryDetailDTO?> GetCategoryAsync(int categoryId, bool hideUnpublished = false);

        public Task<List<CategoryDTO>> GetCategoriesByNameAsync(string categoryName, int resultLimit);

        public Task<CategoryDTO?> CreateCategoryAsync(CategoryRequestDTO categoryDTO);

        public Task<CategoryDTO?> UpdateCategoryAsync(int id, CategoryRequestDTO categoryDTO);

        public Task<ResponseEnum> DeleteCategoryByIdAsync(int categoryId);
    }
}
