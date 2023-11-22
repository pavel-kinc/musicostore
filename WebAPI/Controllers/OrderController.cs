using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using static WebAPI.Helpers.DTOMapper;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly SeminarDbContext _dbContext;

        public OrderController(SeminarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read()
        {
            var order = await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .Select(o => MapToOrderDTO(o))
                .ToListAsync();

            if (order == null)
            {
                return NotFound("No orders were found.");
            }

            return Ok(order);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var order = await GetOrderById(id);

            if (order == null)
            {
                return NotFound("No order was found.");
            }

            return Ok(MapToOrderDTO(order));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(OrderCreateDTO orderCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await IsUserValidAsync(orderCreateDTO) == false)
            {
                return NotFound($"User not found: id {orderCreateDTO.UserId} does not exist");
            }

            var order = new Order() { UserId = orderCreateDTO.UserId };

            _dbContext.Orders
                .Add(order);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToOrderDTO(order));
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> Update(int id , OrderCreateDTO orderCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await GetOrderById(id);

            if (order == null)
            {
                return NotFound($"Order not found: id {id} does not exist");
            }

            if (await IsUserValidAsync(orderCreateDTO) == false)
            {
                return NotFound($"User not found: id {orderCreateDTO.UserId} does not exist");
            }

            order.UserId = orderCreateDTO.UserId;

            _dbContext.Orders
                .Update(order);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToOrderDTO(order));
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await GetOrderById(id);

            if (order == null)
            {
                return NotFound("No order was found.");
            }

            try
            {
                _dbContext.Orders
                .Remove(order);
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Can't delete this order due to foreign key constraints.");
            }

            return Ok();
        }

        private async Task<Order?> GetOrderById(int id)
        {
            return await _dbContext.Orders
                .Where(o => o.Id == id)
                .FirstOrDefaultAsync();
        }

        private async Task<bool> IsUserValidAsync(OrderCreateDTO orderCreateDTO)
        {
            var user = await _dbContext.Users
                .Where(u => u.Id == orderCreateDTO.UserId)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return false;
            }
            return true;
        }
    }
}
