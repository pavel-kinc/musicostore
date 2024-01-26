using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MusicoStore.MVC;
using WebMVC.Models;
using WebMVC.Models.Category;

namespace WebMVC.Controllers
{
    [Route("categories")]
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public CategoryController(ICategoryService categoryService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _categoryService = categoryService;
            _userManager = userManager;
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

        [HttpGet("detail/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"{Constants.CategoryCacheKey}{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out CategoryDetailViewModel? cachedCategory))
            {
                bool hideUnpublished = !User.IsInRole("Admin");
                
                var category = await _categoryService.GetCategoryAsync(id, hideUnpublished);
                if (category == null)
                {
                    return NotFound();
                }

                cachedCategory = category.Adapt<CategoryDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Constants.CacheTime));
                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedCategory, cacheEntryOptions);
            }

            return View(cachedCategory);
        }

        [HttpGet("create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CategoryCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // return View(model);
                return BadRequest(ModelState);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var category = model.Adapt<CategoryRequestDTO>();

            var postResult = await _categoryService.CreateCategoryAsync(category);

            if(postResult == null)
            {
                return View("UserError", new UserErrorViewModel { Message = "Creation failed" });
            }

            return RedirectToAction(nameof(List));
        }

        [HttpGet("edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category.Adapt<CategoryUpdateViewModel>());
        }

        [HttpPost("edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, CategoryUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
                // return BadRequest(ModelState);
            }

            var category = model.Adapt<CategoryRequestDTO>();

            var categoryResult = await _categoryService.UpdateCategoryAsync(id, category);

            if (categoryResult == null)
            {
                return View("UserError", new UserErrorViewModel { Message = "Edit failed" });
            }
            
            string cacheKey = $"{Constants.CategoryCacheKey}{id}";
            _memoryCache.Remove(cacheKey);

            return RedirectToAction(nameof(List));
        }

        [HttpGet("delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetCategoryAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category.Adapt<CategoryDeleteViewModel>());
        }

        [HttpPost("delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Perform the deletion
            var res = await _categoryService.DeleteCategoryByIdAsync(id);

            if (res == BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                // Remove the cached item, if applicable
                string cacheKey = $"{Constants.CategoryCacheKey}{id}";
                _memoryCache.Remove(cacheKey);
                
                return View();
            }
            return View("UserError", new UserErrorViewModel { Message = "Cannot be deleted, product with this category exists"});
        }
    }
}