using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
