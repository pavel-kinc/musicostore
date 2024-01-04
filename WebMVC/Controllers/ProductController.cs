using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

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
        
        // [HttpGet("list")]
        // [AllowAnonymous]
        // public async Task<IActionResult> List(int page = 1, int pageSize = 10)
        // {
        //     var (products, totalCount) = await _productService.GetProductsAsync(page, pageSize);
        //
        //     if (!products.Any())
        //     {
        //         return NotFound();
        //     }
        //
        //     var viewModel = new PostListViewModel
        //     {
        //         Posts = posts.Adapt<IList<ProductDetailViewModel>>(),
        //         CurrentPage = page,
        //         // we need to get the upper number of pages ... therefore
        //         // this of this is is 11 posts were returned, we wish to change `1.1` (result) to `2`
        //         TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        //     };
        //
        //     return View(viewModel);
        // }
    }
}