using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models;
using WebMVC.Models.Order;

namespace WebMVC.Controllers
{
    [Authorize]
    [Route("orders")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public OrderController(IOrderService orderService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _orderService = orderService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        private async Task<bool> IsUserAdmin()
        {
            var user = await _userManager.GetUserAsync(User);
            return (await _userManager.GetRolesAsync(user!)).Contains("Admin");
        }

        [HttpGet("/admin/list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListAllOrders()
        {
            return await ListOrders(null);
        }

        [HttpGet("list/{userId}")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> ListUserOrders(int userId)
        {
            return await ListOrders(userId);
        }

        private async Task<IActionResult> ListOrders(int? userId)
        {
            var orders = await _orderService.GetOrdersAsync();

            if (userId.HasValue)
            {
                orders = orders.Where(a => a.UserId == userId.Value).ToList();
            }

            if (!orders.Any())
            {
                return NotFound();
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
            string cacheKey = $"OrderDetail_{id}";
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
                    .SetSlidingExpiration(TimeSpan.FromSeconds(5));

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

            if (await IsUserAdmin())
            {
                return RedirectToAction(nameof(ListAllOrders));
            }

            return RedirectToAction(nameof(ListUserOrders));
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

            var order = model.Adapt<OrderCreateDTO>();

            var orderResult = await _orderService.UpdateOrderAsync(id, order);

            if (await IsUserAdmin())
            {
                return RedirectToAction(nameof(ListAllOrders));
            }

            return RedirectToAction(nameof(ListUserOrders));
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

            // Remove the cached item, if applicable
            string cacheKey = $"orderDetail_{id}";
            _memoryCache.Remove(cacheKey);

            if (res == BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                return View();
            }

            return View("UserError", new UserErrorViewModel { Message = "Cannot be deleted" });
        }
    }
}