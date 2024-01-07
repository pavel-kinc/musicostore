using BusinessLayer.Services;
using DataAccessLayer.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebMVC.Models.Order;

namespace WebMVC.Controllers
{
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

        [HttpGet("/admin/list")]
        // [Authorize(Roles = "Admin")] TODO UNCOMMENT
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
    }
}