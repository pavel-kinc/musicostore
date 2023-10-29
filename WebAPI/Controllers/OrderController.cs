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
                return BadRequest("No Products were found.");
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
                return BadRequest("No Product was found.");
            }

            return Ok(order);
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
