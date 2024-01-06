using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface ICategoryService : IBaseService
    {
        public Task<List<CategoryDTO>> GetCategoriesAsync(int[]? categoryIds = null);

        public Task<CategoryDTO?> GetCategoryAsync(int categoryId);

        public Task<CategoryDTO?> CreateCategoryAsync(CategoryDTO categoryDTO);

        public Task<CategoryDTO?> UpdateCategoryAsync(CategoryDTO categoryDTO);

        public Task<ResponseEnum> DeleteCategoryByIdAsync(int categoryId);
    }
}
