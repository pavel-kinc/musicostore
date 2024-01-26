using Microsoft.AspNetCore.Mvc;
using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using BusinessLayer.Services.Order;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read(bool? convertToXml = false)
        {
            var orders = await _orderService.GetOrdersAsync();

            return Ok(orders);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id, bool? convertToXml = false)
        {
            var order = await _orderService.GetOrderAsync(id);

            if (order == null)
            {
                return NotFound("No order was found.");
            }

            return Ok(order);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(OrderCreateDTO orderCreateDTO, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var order, var response) = await _orderService.CreateOrderAsync(orderCreateDTO);

            return response switch 
            {
                ResponseEnum.Ok => Ok(order),
                ResponseEnum.Invalid => ValidationProblem("No such user exists"),
                _ => BadRequest()
            };
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> Update(int id, OrderCreateDTO orderCreateDTO, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var order, var response) = await _orderService.UpdateOrderAsync(id, orderCreateDTO);

            return response switch
            {
                ResponseEnum.Ok => Ok(order),
                ResponseEnum.NotFound => NotFound("Order not found: id {id} does not exist"),
                ResponseEnum.Invalid => ValidationProblem("No such user exists"),
                _ => BadRequest()
            };
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> Delete(int id, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _orderService.DeleteOrderAsync(id);

            return response switch
            {
                ResponseEnum.Ok => Ok(),
                ResponseEnum.NotFound => NotFound("No order was found."),
                ResponseEnum.BadRequest => BadRequest("Can't delete this order due to foreign key constraints."),
                _ => BadRequest()
            } ;
        }
    }
}
