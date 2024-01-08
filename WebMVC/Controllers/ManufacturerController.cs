using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers
{
    [Route("manufacturers")]
    public class ManufacturerController : Controller
    {
        private readonly IManufacturerService _manufacturerService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public ManufacturerController(IManufacturerService manufacturerService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _manufacturerService = manufacturerService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }
        
        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List()
        {
            var manufacturers = await _manufacturerService.GetManufacturersAsync();

            if (!manufacturers.Any())
            {
                return NotFound();
            }

            var viewModel = new ManufacturerListViewModel
            {
                Manufacturers = manufacturers.Adapt<List<ManufacturerDetailViewModel>>()
            };

            return View(viewModel);
        }
        
        [HttpGet("detail/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"ManufacturerDetail_{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out ManufacturerDetailViewModel? cachedManufacturer))
            {
                var manufacturer = await _manufacturerService.GetManufacturerAsync(id);
                if (manufacturer == null)
                {
                    return NotFound();
                }

                cachedManufacturer = manufacturer.Adapt<ManufacturerDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromSeconds(5));
                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedManufacturer, cacheEntryOptions);
            }

            return View(cachedManufacturer);
        }
    }
}