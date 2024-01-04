using BusinessLayer.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Product;

namespace WebMVC.Controllers
{
    [Route("products")]
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMemoryCache _memoryCache;

        public ProductController(IProductService productService, IMemoryCache memoryCache)
        {
            _productService = productService;
            _memoryCache = memoryCache;
        }
        
        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List(int page = 1, int pageSize = 10)
        {
            var (products, totalCount) = await _productService.GetProductsAsync(page, pageSize);
        
            if (!products.Any())
            {
                return NotFound();
            }
        
            var viewModel = new ProductListViewModel
            {
                Products = products.Adapt<List<ProductDetailViewModel>>(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        
            return View(viewModel);
        }
    }
}