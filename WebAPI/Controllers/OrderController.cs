using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;
using WebAPI.Models;
using static WebAPI.Helpers.DTOMapper;
using BusinessLayer.Services;
using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        // TODO delete
        private readonly SeminarDbContext _dbContext;
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService, SeminarDbContext dbContext)
        {
            _orderService = orderService;
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read()
        {
            var orders = await _orderService.GetOrdersAsync();

            return Ok(orders);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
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
        public async Task<IActionResult> Create(OrderCreateDTO orderCreateDTO)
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
        public async Task<IActionResult> Update(int id, OrderCreateDTO orderCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var order, var response) = await _orderService.UpdateOrderAsync(orderCreateDTO);

            //return NotFound($"Order not found: id {id} does not exist");
            //return NotFound($"User not found: id {orderCreateDTO.UserId} does not exist");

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
        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _orderService.DeleteOrderByIdAsync(id);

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
