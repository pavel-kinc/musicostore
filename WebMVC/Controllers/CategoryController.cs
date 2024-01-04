using BusinessLayer.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Category;

namespace WebMVC.Controllers
{
    [Route("categories")]
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IMemoryCache _memoryCache;

        public CategoryController(ICategoryService categoryService, IMemoryCache memoryCache)
        {
            _categoryService = categoryService;
            _memoryCache = memoryCache;
        }

        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List()
        {
            var categories = await _categoryService.GetCategoriesAsync();

            if (!categories.Any())
            {
                return NotFound();
            }

            var viewModel = new CategoryListViewModel
            {
                Categories = categories.Adapt<List<CategoryDetailViewModel>>()
            };

            return View(viewModel);
        }
    }
}