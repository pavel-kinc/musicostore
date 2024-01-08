using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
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
            
            await _orderService.SetStatusOrderAsync(id, model.Status);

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

            // Remove the cached item, if applicable
            string cacheKey = $"OrderDetail_{id}";
            _memoryCache.Remove(cacheKey);

            if (res == BusinessLayer.Helpers.ResponseEnum.Ok)
            {
                return View();
            }

            return View("UserError", new UserErrorViewModel { Message = "Cannot be deleted" });
        }

        [HttpGet("cart")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> Cart()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var cartOrder = await _orderService.GetOpenOrderForUserAsync(user.UserId);

            if (cartOrder == null)
            {
                return View(); // Empty cart
            }

            return View(cartOrder.Adapt<OrderDetailViewModel>());
        }

        [HttpPost("cart/add-to-cart")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> AddToCart(int productId, int quantity, double productPrice)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            // Check for an existing open order
            var openOrder = await _orderService.GetOpenOrderForUserAsync(user.UserId);

            if (openOrder == null)
            {
                // Create a new order if no open order exists
                (openOrder, var status) = await _orderService.CreateOrderAsync(new OrderCreateDTO { UserId = user.UserId });
                if (status != ResponseEnum.Ok || openOrder == null)
                {
                    // TODO change to an internal error
                    return View("UserError", new UserErrorViewModel { Message = "Order could not be created" });
                }
            }

            var existingOrderProduct = openOrder.OrderProducts?.FirstOrDefault(op => op.ProductId == productId);

            if (existingOrderProduct != null)
            {
                // Update existing product in order
                var orderProductCreateDTO = new OrderProductCreateDTO
                {
                    OrderId = openOrder.Id,
                    ProductId = existingOrderProduct.ProductId,
                    ProductPrice = existingOrderProduct.ProductPrice,
                    Amount = existingOrderProduct.Amount + quantity
                };

                var (orderProduct, updateStatus) = await _orderProductService.UpdateOrderProductAsync(openOrder.Id, existingOrderProduct.ProductId, orderProductCreateDTO);
                if (updateStatus != ResponseEnum.Ok)
                {
                    return View("UserError", new UserErrorViewModel { Message = "Unable to update product quantity in order" });
                }
            }
            else
            {
                // Add a new product to the order
                var orderProductCreateDTO = new OrderProductCreateDTO
                {
                    OrderId = openOrder.Id,
                    ProductId = productId,
                    ProductPrice = productPrice,
                    Amount = quantity
                };

                var (orderProduct, createStatus) = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);
                if (createStatus != ResponseEnum.Ok)
                {
                    return View("UserError", new UserErrorViewModel { Message = "Unable to add product to order" });
                }
            }

            return RedirectToAction("Cart");
        }

        [HttpPost("update-product")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> UpdateProductAmount(int orderId, int productId, double productPrice, int newAmount)
        {
            var orderProductCreateDTO = new OrderProductCreateDTO
            {
                OrderId = orderId,
                ProductId = productId,
                ProductPrice = productPrice,
                Amount = newAmount
            };
            var (_, status) = await _orderProductService.UpdateOrderProductAsync(orderId, productId, orderProductCreateDTO);
            if (status != ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Could not update product amount in cart" });
            }

            return RedirectToAction("Cart");
        }

        [HttpPost("delete-product")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> DeleteProductFromOrder(int orderId, int productId)
        {
            var status = await _orderProductService.DeleteOrderProductAsync(orderId, productId);
            if (status != ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Could not remove product from cart" });
            }
            return RedirectToAction("Cart");
        }

        [HttpPost("cart/pay-order")]
        [Authorize(Roles = "User, Admin")]
        public async Task<IActionResult> PayOrder(int orderId)
        {
            var status = await _orderService.SetStatusOrderAsync(orderId, OrderStatusEnum.Paid);
            if (status != ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Unable to process payment" });
            }
            return RedirectToAction("List");
        }
    }
}