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

        [HttpGet("list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListAllOrders()
        {
            var orders = await _orderService.GetOrdersAsync();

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

        [HttpGet("list")]
        [Authorize(Roles = "user")]
        public async Task<IActionResult> ListUserOrders(int userId)
        {
            var orders = (await _orderService.GetOrdersAsync())
                .Where(a => a.UserId == userId).ToList();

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