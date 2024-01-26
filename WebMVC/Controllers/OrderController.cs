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
using WebMVC.Models.Order;

namespace WebMVC.Controllers
{
    [Authorize]
    [Route("orders")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IOrderProductService _orderProductService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public OrderController(IOrderService orderService, IOrderProductService orderProductService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _orderService = orderService;
            _orderProductService = orderProductService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        [HttpGet("list")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> List()
        {
            var orders = await _orderService.GetOrdersAsync();

            var user = await _userManager.GetUserAsync(User);
            var isAdmin = (await _userManager.GetRolesAsync(user!)).Contains("Admin");

            if (!(isAdmin))
            {
                orders = orders.Where(a => a.UserId == user!.UserId).ToList();
            }

            var viewModel = new OrderListViewModel
            {
                Orders = orders.Adapt<List<OrderDetailViewModel>>()
            };

            return View("List", viewModel);
        }

        [HttpGet("detail/{id:int}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Detail(int id)
        {
            string cacheKey = $"{Constants.OrderCacheKey}{id}";
            if (!_memoryCache.TryGetValue(cacheKey, out OrderDetailViewModel? cachedOrder))
            {
                var order = await _orderService.GetOrderAsync(id);
                if (order == null)
                {
                    return NotFound();
                }

                cachedOrder = order.Adapt<OrderDetailViewModel>();

                // Set cache options
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Constants.CacheTime));

                // Save data in cache.
                _memoryCache.Set(cacheKey, cachedOrder, cacheEntryOptions);
            }

            return View(cachedOrder);
        }

        [HttpGet("create")]
        [Authorize(Roles = "User, Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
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

            var order = model.Adapt<OrderCreateDTO>();

            var postResult = await _orderService.CreateOrderAsync(order);

            return RedirectToAction(nameof(List));
        }

        [HttpGet("edit/{id:int}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetOrderAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order.Adapt<OrderUpdateViewModel>());
        }

        [HttpPost("edit/{id:int}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Edit(int id, OrderUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
                // return BadRequest(ModelState);
            }

            foreach (var orderProduct in model.OrderProducts!)
            {
                if (orderProduct.Amount < 1)
                {
                    await _orderProductService.DeleteOrderProductAsync(id, orderProduct.ProductId);
                    continue;
                }
                var orderProductDTO = orderProduct.Adapt<OrderProductCreateDTO>();
                orderProductDTO.OrderId = id;
                await _orderProductService.UpdateOrderProductAsync(id, orderProduct.ProductId, orderProductDTO);
            }

            await _orderService.SetStatusAndAddressOrderAsync(id, model.Status, model.Address);
            
            // Remove the cached item, if applicable
            string cacheKey = $"{Constants.OrderCacheKey}{id}";
            _memoryCache.Remove(cacheKey);

            return RedirectToAction(nameof(List));
        }

        [HttpGet("delete/{id:int}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.GetOrderAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order.Adapt<OrderDeleteViewModel>());
        }

        [HttpPost("delete/{id:int}")]
        [Authorize(Roles = "User, Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Perform the deletion
            var res = await _orderService.DeleteOrderAsync(id);

            if (res == BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                // Remove the cached item, if applicable
                string cacheKey = $"{Constants.OrderCacheKey}{id}";
                _memoryCache.Remove(cacheKey);
                
                return View();
            }

            return View("UserError", new UserErrorViewModel { Message = "Deletion failed" });
        }
    }
}