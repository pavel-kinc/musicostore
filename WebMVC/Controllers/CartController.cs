using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.Order;
using WebMVC.Models;
using BusinessLayer.Services;
using BusinessLayer.Services.Order;
using BusinessLayer.Services.OrderProduct;
using Microsoft.Extensions.Caching.Memory;
using Mapster;

namespace WebMVC.Controllers
{
    [Authorize]
    [Route("cart")]
    public class CartController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IOrderProductService _orderProductService;
        private readonly IProductService _productService;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public CartController(IOrderService orderService, IOrderProductService orderProductService, IProductService productService, UserManager<LocalIdentityUser> userManager,
            IMemoryCache memoryCache)
        {
            _orderService = orderService;
            _orderProductService = orderProductService;
            _productService = productService;
            _userManager = userManager;
            _memoryCache = memoryCache;
        }

        [HttpGet("")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Index()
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

        [HttpPost("add-to-cart")]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int amount, double productPrice, int productStock)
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
                    return View("UserError", new UserErrorViewModel { Message = "Order could not be created" });
                }
            }

            var existingOrderProduct = openOrder.OrderProducts?.FirstOrDefault(op => op.ProductId == productId);

            if (existingOrderProduct != null)
            {
                var newAmount = existingOrderProduct.Amount + amount;

                // Update existing product in order
                var orderProductCreateDTO = new OrderProductCreateDTO
                {
                    OrderId = openOrder.Id,
                    ProductId = existingOrderProduct.ProductId,
                    ProductPrice = existingOrderProduct.ProductPrice,
                    Amount = newAmount > productStock ? productStock : newAmount,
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
                    Amount = amount
                };

                var (orderProduct, createStatus) = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);
                if (createStatus != ResponseEnum.Ok)
                {
                    return View("UserError", new UserErrorViewModel { Message = "Unable to add product to order" });
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost("update-product")]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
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

            return RedirectToAction("Index");
        }

        [HttpPost("delete-product")]
        [Authorize(Roles = "User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductFromOrder(int orderId, int productId)
        {
            var status = await _orderProductService.DeleteOrderProductAsync(orderId, productId);
            if (status != ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Could not remove product from cart" });
            }
            return RedirectToAction("Index");
        }

        [HttpPost("pay-order")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> PayOrder()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var openOrder = await _orderService.GetOpenOrderForUserAsync(user.UserId);

            if (openOrder == null || openOrder.OrderProducts == null || !openOrder.OrderProducts.Any())
            {
                return View("UserError", new UserErrorViewModel { Message = "Unable to process payment" });
            }

            var orderStatus = await _orderService.SetStatusOrderAsync(openOrder.Id, OrderStatusEnum.Paid);
            if (orderStatus != ResponseEnum.Ok)
            {
                return View("UserError", new UserErrorViewModel { Message = "Unable to process payment" });
            }

            foreach (var orderProduct in openOrder.OrderProducts)
            {
                var productStatus = await _productService.UpdateProductStockAsync(orderProduct.Product.Id, orderProduct.Amount);
                if (productStatus != ResponseEnum.Ok)
                {
                    return View("UserError", new UserErrorViewModel { Message = "Unable to process payment" });
                }
            }

            return RedirectToAction("List", "Order");
        }
    }
}
