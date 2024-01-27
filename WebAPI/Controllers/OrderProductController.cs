using BusinessLayer.DTOs;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Helpers;
using BusinessLayer.Services.OrderProduct;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderProductController : Controller
    {
        private readonly IOrderProductService _orderProductService;

        public OrderProductController(IOrderProductService orderProductService)
        {
            _orderProductService = orderProductService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read(bool? convertToXml = false)
        {
            var orderProductDTOs = await _orderProductService.GetProductOrdersAsync();

            return Ok(orderProductDTOs);
        }

        [HttpGet]
        [Route("get")]
        public async Task<IActionResult> Get(int orderId, int productId, bool? convertToXml = false)
        {
            var orderProduct = await _orderProductService.GetOrderProductAsync(orderId, productId);

            if (orderProduct == null)
            {
                return NotFound($"OrderProduct not found for OrderId {orderId} and ProductId {productId}");
            }

            return Ok(orderProduct);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(OrderProductCreateDTO orderProductCreateDTO, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var orderProduct, var response) = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);

            return response switch
            {
                ResponseEnum.NotFound => NotFound("Order or Product not found"),
                ResponseEnum.BadRequest => Conflict("OrderProduct already exists"),
                ResponseEnum.Ok => Ok(orderProduct),
                _ => BadRequest()
            };
        }

        [HttpPut]
        [Route("update")]
        public async Task<IActionResult> Update(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var orderProduct, var response) = await _orderProductService.UpdateOrderProductAsync(orderId, productId, orderProductCreateDTO);


            return response switch
            {
                ResponseEnum.NotFound => NotFound("Order, Product or OrderProduct not found"),
                ResponseEnum.Ok => Ok(orderProduct),
                _ => BadRequest()
            };
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<IActionResult> Delete(int orderId, int productId, bool? convertToXml = false)
        {
            var response = await _orderProductService.DeleteOrderProductAsync(orderId, productId);

            return response switch
            {
                ResponseEnum.NotFound => NotFound($"OrderProduct not found for OrderId {orderId} and ProductId {productId}"),
                ResponseEnum.Ok => Ok(),
                _ => BadRequest()
            };
        }
    }
}