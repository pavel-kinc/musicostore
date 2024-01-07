using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models;
using WebMVC.Models.Product;

namespace WebMVC.Controllers
{
    [Route("products")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public ProductController(IProductService productService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _productService = productService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List(ProductListViewModel model, int page = 1, int pageSize = 10)
        {
            model.SearchForm ??= new ProductSearchFormViewModel();

            var searchModel = model.SearchForm;

            if (!User.IsInRole("Admin"))
            {
                searchModel.IsPublished = true;
            }

            var (products, totalCount) = await _productService.GetProductsParamsAsync(
                searchModel.Name, searchModel.Description,
                searchModel.LowerPrice, searchModel.HigherPrice,
                searchModel.CategoryName, searchModel.ManufacturerName,
                searchModel.IsPublished, page: page, pageSize: pageSize);

            if (!products.Any())
            {
                return NotFound();
            }
            var viewModel = new ProductListViewModel
            {
                Products = products.Adapt<List<ProductSummaryViewModel>>(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                SearchForm = searchModel.Adapt<ProductSearchFormViewModel>(),
            };
            return View(viewModel);
        }

        [HttpGet("detail/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"ProductDetail_{id}";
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
                    .SetSlidingExpiration(TimeSpan.FromSeconds(5));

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

        [HttpPost("create")]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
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

            var product = model.Adapt<ProductDTO>();

            var postResult = await _productService.CreateProductAsync(product);

            return RedirectToAction(nameof(HomeController.Index), "Home");
            // It would have been better to redirect to the Update/Detail Page.
            // return RedirectToAction(nameof(Edit), new { id = postResult.PostId });
        }
        
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product.Adapt<ProductUpdateViewModel>());
        }

        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id, ProductUpdateViewModel model)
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

            var product = model.Adapt<ProductDTO>();

            var productResult = await _productService.UpdateProductAsync(id, product);

            return View(productResult.Adapt<ProductUpdateViewModel>());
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
            await _productService.DeleteProductByIdAsync(id);

            // Remove the cached item, if applicable
            string cacheKey = $"ProductDetail_{id}";
            _memoryCache.Remove(cacheKey);

            return RedirectToAction(nameof(List));
        }
    }
}