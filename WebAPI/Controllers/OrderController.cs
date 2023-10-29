using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using WebAPI.Models;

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
        public async Task<IActionResult> GetOrderList()
        {
            var order = await _dbContext.Orders
                .Include(o => o.Products)
                .Select(o => MapToDetailModel(o))
                .ToListAsync();

            if (order == null)
            {
                return BadRequest("No orders were found.");
            }

            return Ok(order);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _dbContext.Orders
                .AsNoTracking()
                .Include(o => o.Products)
                .Where(o => o.Id == id)
                .Select(o => MapToDetailModel(o))
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return BadRequest("No order was found.");
            }

            return Ok(order);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await GetOrderById(id);

            if (order == null)
            {
                return BadRequest("No order was found.");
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
                .AsNoTracking()
                .Where(o => o.Id == id)
                .FirstOrDefaultAsync();
        }

        private static OrderDetailModel? MapToDetailModel(Order o)
        {
            if (o.Products == null)
            {
                return null;
            }
            return new OrderDetailModel
            {
                Id = o.Id,
                UserId = o.UserId,
                TotalPrice = o.TotalPrice,
                OrderProductIds = o.Products.Select(p => p.Id).ToList(),
                OrderProductNames = o.Products.Select(p => p.Name).ToList(),
            };
        }
    }
}
