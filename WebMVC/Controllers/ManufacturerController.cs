using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MusicoStore.MVC;
using WebMVC.Models;
using WebMVC.Models.Manufacturer;

namespace WebMVC.Controllers
{
    [Route("manufacturers")]
    public class ManufacturerController : Controller
    {
        private readonly IManufacturerService _manufacturerService;
        private readonly IMemoryCache _memoryCache;

        public ManufacturerController(IManufacturerService manufacturerService, IMemoryCache memoryCache)
        {
            _manufacturerService = manufacturerService;
            _memoryCache = memoryCache;
        }
        
        [HttpGet("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List(bool showPopup = false)
        {
            ViewBag.ShowPopup = showPopup;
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
            string cacheKey = $"{Constants.ManufacturerCacheKey}{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out ManufacturerDetailViewModel? cachedManufacturer))
            {
                bool hideUnpublished = !User.IsInRole("Admin");
                var manufacturer = await _manufacturerService.GetManufacturerAsync(id, hideUnpublished);
                if (manufacturer == null)
                {
                    return NotFound();
                }

                cachedManufacturer = manufacturer.Adapt<ManufacturerDetailViewModel>();

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Constants.CacheTime));
                _memoryCache.Set(cacheKey, cachedManufacturer, cacheEntryOptions);
            }

            return View(cachedManufacturer);
        }
        
        [HttpGet("create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ManufacturerCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = model.Adapt<ManufacturerRequestDTO>();

            var postResult = await _manufacturerService.CreateManufacturerAsync(manufacturer);

            if (postResult == null)
            {
                return View("UserError", new UserErrorViewModel { Message = "Creation failed" });
            }

            return RedirectToAction(nameof(List), new { showPopup = true });
        }

        [HttpGet("edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var manufacturer = await _manufacturerService.GetManufacturerAsync(id);

            if (manufacturer == null)
            {
                return NotFound();
            }

            return View(manufacturer.Adapt<ManufacturerUpdateViewModel>());
        }

        [HttpPost("edit/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, ManufacturerUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var manufacturer = model.Adapt<ManufacturerRequestDTO>();

            var manufacturerResult = await _manufacturerService.UpdateManufacturerAsync(id, manufacturer);

            if (manufacturerResult == null)
            {
                return View("UserError", new UserErrorViewModel { Message = "Edit failed" });
            }
            
            string cacheKey = $"{Constants.ManufacturerCacheKey}{id}";
            _memoryCache.Remove(cacheKey);

            return RedirectToAction(nameof(List), new { showPopup = true });
        }

        [HttpGet("delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var manufacturer = await _manufacturerService.GetManufacturerAsync(id);

            if (manufacturer == null)
            {
                return NotFound();
            }

            return View(manufacturer.Adapt<ManufacturerDeleteViewModel>());
        }

        [HttpPost("delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var res = await _manufacturerService.DeleteManufacturerByIdAsync(id);

            if (res == ResponseEnum.Ok)
            {
                string cacheKey = $"{Constants.ManufacturerCacheKey}{id}";
                _memoryCache.Remove(cacheKey);
                
                return View();
            }
            return View("UserError", new UserErrorViewModel { Message = "Cannot be deleted, product with this manufacturer exists"});
        }
    }
}