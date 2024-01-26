using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using MusicoStore.MVC;
using Newtonsoft.Json;
using System.Linq;
using WebMVC.Models;
using WebMVC.Models.Product;

namespace WebMVC.Controllers
{
    [Route("products")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public ProductController(IProductService productService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache, ICategoryService categoryService, IManufacturerService manufacturerService)
        {
            _productService = productService;
            _userManager = userManager;
            _memoryCache = memoryCache;
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
        }

        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List(ProductListViewModel model, int page = 1, int pageSize = 10, bool get = true)
        {   
            return View(await ListHelper(model, page, pageSize));
        }

        [HttpPost("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List(ProductListViewModel model, int page = 1, int pageSize = 10)
        {
            
            return View(await ListHelper(model, page, pageSize));
        }

        private async Task<ProductListViewModel> ListHelper(ProductListViewModel model, int page, int pageSize)
        {
            model.SearchForm ??= new ProductSearchFormViewModel();
            if (model.SearchForm.CategoryNames == null)
            {
                model.SearchForm.CategoryNames = "[]";
            }
            if (model.SearchForm.ManufacturerNames == null)
            {
                model.SearchForm.ManufacturerNames = "[]";
            }
            List<string>? selectedCategories = JsonConvert.DeserializeObject<List<string>>(model.SearchForm.CategoryNames);
            List<string>? selectedManufacturers = JsonConvert.DeserializeObject<List<string>>(model.SearchForm.ManufacturerNames);

            var searchModel = model.SearchForm;

            if (!User.IsInRole("Admin"))
            {
                searchModel.IsPublished = true;
            }

            var (products, totalCount) = await _productService.GetProductsParamsAsync(
                searchModel.Name, searchModel.Description,
                searchModel.LowerPrice, searchModel.HigherPrice,
                selectedCategories, selectedManufacturers,
                searchModel.IsPublished, page: page, pageSize: pageSize);

            searchModel.CategoryOptions = await _categoryService.GetCategoriesAsync();
            searchModel.ManufacturerOptions = await _manufacturerService.GetManufacturersAsync();

            var viewModel = new ProductListViewModel
            {
                Products = products.Adapt<List<ProductSummaryViewModel>>(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                SearchForm = searchModel.Adapt<ProductSearchFormViewModel>(),
            };

            return viewModel;
        }

        [HttpGet("detail/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"{Constants.ProductCacheKey}{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out ProductDetailViewModel? cachedProduct))
            {
                var product = await _productService.GetProductAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                cachedProduct = product.Adapt<ProductDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Constants.CacheTime));

                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedProduct, cacheEntryOptions);
            }

            return View(cachedProduct);
        }

        [HttpGet("publish/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Publish(int id)
        {
            var result = await _productService.PublishProductAsync(id, true);
            if(result != BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Something went wrong" });
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpGet("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ProductCreateViewModel model = new ProductCreateViewModel();
            model.CategoryOptions = await GetCategoryOptions();
            model.ManufacturerOptions = await GetManufacturerOptions();

            return View(model);
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CategoryOptions = await GetCategoryOptions();
                model.ManufacturerOptions = await GetManufacturerOptions();
                return View(model);
            }

            var product = model.Adapt<ProductDTO>();
            ResolveCategories(product);

            var (postResult, response) = await _productService.CreateProductAsync(product);

            if (response == ResponseEnum.Ok)
            {
                return RedirectToAction(nameof(Detail), new { id = postResult!.Id });
            }
            return View("UserError", new UserErrorViewModel { Message = "Creation failed" });
        }
        
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductAsync(id);
            

            if (product == null)
            {
                return NotFound();
            }
            var model = product.Adapt<ProductUpdateViewModel>();
            model.CategoryIds = product.Categories != null ? product.Categories.Select(c => c.Id).ToList() : new List<int>();
            int? primaryId = product.PrimaryCategory != null && product.Categories != null ? 
                product.Categories.ToList().FindIndex(c => c.Name == product.PrimaryCategory.Name) : null;
            model.PrimaryCategoryId = primaryId.HasValue ? product.Categories?.ElementAt(primaryId.Value)?.Id : null;
            model.CategoryOptions = await GetCategoryOptions();
            model.ManufacturerOptions = await GetManufacturerOptions();

            return View(model);
        }

        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id, ProductUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                //model.CategoryOptions = await GetCategoryOptions();
                //model.ManufacturerOptions = await GetManufacturerOptions();
                //return View(model);
                return View("UserError", new UserErrorViewModel { Message = "Edit failed" });
            }

            var product = model.Adapt<ProductDTO>();

            ResolveCategories(product);
            
            
            var (productResult, response) = await _productService.UpdateProductAsync(id, product);

            if (response == ResponseEnum.Ok)
            {
                string cacheKey = $"{Constants.ProductCacheKey}{id}";
                _memoryCache.Remove(cacheKey);
                
                return RedirectToAction(nameof(List));
            }

            return View("UserError", new UserErrorViewModel { Message = "Edit failed" });
        }

        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product.Adapt<ProductDeleteViewModel>());
        }

        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Check if the product exists
            var product = await _productService.GetProductAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            // Perform the deletion
            var res = await _productService.DeleteProductByIdAsync(id);
            
            if (res == BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                // Remove the cached item, if applicable
                string cacheKey = $"{Constants.ProductCacheKey}{id}";
                _memoryCache.Remove(cacheKey);
                
                return RedirectToAction(nameof(List));        
            }

            return View("UserError", new UserErrorViewModel { Message = "Cannot be deleted, product exists in order" });
        }

        private async Task<List<SelectListItem>> GetManufacturerOptions()
        {
            List<ManufacturerDTO> manufacturers = await _manufacturerService.GetManufacturersAsync();

            var options = manufacturers.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();

            return options;
        }

        private async Task<List<SelectListItem>> GetCategoryOptions()
        {

            List<CategoryDTO> categories = await _categoryService.GetCategoriesAsync();

            // Populate CategoryOptions
            var options = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();


            return options;
        }

        private void ResolveCategories(ProductDTO product)
        {
            if (product.CategoryIds != null && product.PrimaryCategoryId != null)
            {
                var categoryIds = product.CategoryIds.ToList();
                var index = categoryIds.IndexOf((int)product.PrimaryCategoryId);
                if (index == -1)
                {
                    categoryIds.Add((int)product.PrimaryCategoryId);
                    product.PrimaryCategoryId = categoryIds.Count - 1;
                    product.CategoryIds = categoryIds;
                }
                else
                {
                    product.PrimaryCategoryId = index;
                }
            }
        }
    }
}