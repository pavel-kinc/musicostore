using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models;
using WebMVC.Models.Category;
using WebMVC.Models.Manufacturer;
using WebMVC.Models.Product;

namespace WebMVC.Controllers
{
    public class SearchController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;
        private readonly IProductService _productService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public SearchController(ICategoryService categoryService, IManufacturerService manufacturerService, IProductService productService, UserManager<LocalIdentityUser> userManager, IMemoryCache memoryCache)
        {
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
            _productService = productService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
            return View("Search");
        }
        public async Task<ActionResult> Search(string query)
        {
            var manufacturers = await _manufacturerService.GetManufacturersByNameAsync(query);
            var categories = await _categoryService.GetCategoriesByNameAsync(query);
            var products = await _productService.GetProductsByNameAsync(query);

            var viewModel = new SearchViewModel
            {
                Manufacturers = manufacturers.Adapt<List<ManufacturerSearchViewModel>>(),
                Categories = categories.Adapt<List<CategorySearchViewModel>>(),
                Products = products.Adapt<List<ProductSearchViewModel>>(),
            };

            return View("Search", viewModel);
        }
    }
}
