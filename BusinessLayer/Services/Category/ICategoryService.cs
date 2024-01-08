using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface ICategoryService : IBaseService
    {
        public Task<List<CategoryDTO>> GetCategoriesAsync(int[]? categoryIds = null);

        public Task<List<CategoryDTO>> GetCategoriesByNameAsync(string categoryName, int resultLimit);

        public Task<CategoryDTO?> GetCategoryAsync(int categoryId);

        public Task<CategoryDTO?> CreateCategoryAsync(CategoryRequestDTO categoryDTO);

        public Task<CategoryDTO?> UpdateCategoryAsync(int id, CategoryRequestDTO categoryDTO);

        public Task<ResponseEnum> DeleteCategoryByIdAsync(int categoryId);
    }
}
