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

        private const int ManufacturersResultLimit = 2;
        private const int CategoriesResultLimitLimit = 3;
        private const int ProductsResultLimit = 5;

        public SearchController(ICategoryService categoryService, IManufacturerService manufacturerService, IProductService productService)
        {
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            return View("Search");
        }
        public async Task<ActionResult> Search(string query = "")
        {
            var manufacturers = await _manufacturerService.GetManufacturersByNameAsync(query, ManufacturersResultLimit);
            var categories = await _categoryService.GetCategoriesByNameAsync(query, CategoriesResultLimitLimit);
            var products = await _productService.GetProductsByNameAsync(query, ProductsResultLimit);

            var viewModel = new SearchViewModel
            {
                searchQuery = query,
                Manufacturers = manufacturers.Adapt<List<ManufacturerSearchViewModel>>(),
                Categories = categories.Adapt<List<CategorySearchViewModel>>(),
                Products = products.Adapt<List<ProductSearchViewModel>>(),
            };

            return View("Search", viewModel);
        }
    }
}
