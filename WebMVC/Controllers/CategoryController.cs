using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public CategoryController(ICategoryService categoryService, UserManager<LocalIdentityUser> userManager, IMemoryCache memoryCache)
        {
            _categoryService = categoryService;
            _memoryCache = memoryCache;
            _userManager = userManager;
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
            string cacheKey = $"CategoryDetail_{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out CategoryDetailViewModel? cachedCategory))
            {
                var category = await _categoryService.GetCategoryAsync(id);
                if (category == null)
                {
                    return NotFound();
                }

                cachedCategory = category.Adapt<CategoryDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    // .SetSlidingExpiration(TimeSpan.FromSeconds(5)); // on each request, expiration will be renewed.
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(5)); // will be cached for a fixed time and that is it.

                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedCategory, cacheEntryOptions);
            }

            return View(cachedCategory);
        }
        
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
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

            var category = model.Adapt<CategoryDTO>();

            var postResult = await _categoryService.CreateCategoryAsync(category);

            return RedirectToAction(nameof(HomeController.Index), "Home");
            // It would have been better to redirect to the Update/Detail Page.
            // return RedirectToAction(nameof(Edit), new { id = postResult.PostId });
        }
        
        [HttpGet("edit/{id:int}")]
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
        public async Task<IActionResult> Edit(int id, CategoryUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
                // return BadRequest(ModelState);
            }

            // if (!await IsUserThePostOwner(id))
            // {
            //     return BadRequest();
            // }

            var category = model.Adapt<CategoryDTO>();

            var categoryResult = await _categoryService.UpdateCategoryAsync(category);

            return View(categoryResult.Adapt<CategoryUpdateViewModel>());
        }
        
        [HttpGet("delete/{id:int}")]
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Check if the category exists
            var category = await _categoryService.GetCategoryAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            // Perform the deletion
            await _categoryService.DeleteCategoryByIdAsync(id);

            // Remove the cached item, if applicable
            string cacheKey = $"CategoryDetail_{id}";
            _memoryCache.Remove(cacheKey);

            return RedirectToAction(nameof(List));
        }

    }
}