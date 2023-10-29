using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateOrder(OrderModel orderModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _dbContext.Users
                .Where(u => u.Id == orderModel.UserId)
                .FirstOrDefaultAsync();

            if (await IsUserValidAsync(orderModel) == false)
            {
                return BadRequest($"User not found: id {orderModel.UserId} does not exist");
            }

            if (await IsProductListValidAsync(orderModel) == false)
            {
                return BadRequest($"Products not found: one of the ids {orderModel.OrderProductIds} does not exist");
            }

            var totalPrice = await _dbContext.Products
                .Where(p => orderModel.OrderProductIds.Contains(p.Id))
                .Select(p => p.Price)
                .SumAsync();

            var products = _dbContext.Products
                .Where(p => orderModel.OrderProductIds.Contains(p.Id)).ToList();

            var order = new Order()
            {
                UserId = orderModel.UserId,
                TotalPrice = totalPrice,
                Products = products
            };

            _dbContext.Orders
                .Add(order);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToDetailModel(order));
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateOrder(int id, OrderModel orderModel)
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

            var user = await _dbContext.Users
                .Where(u => u.Id == orderModel.UserId)
                .FirstOrDefaultAsync();

            if (await IsUserValidAsync(orderModel) == false)
            {
                return BadRequest($"User not found: id {orderModel.UserId} does not exist");
            }

            if (await IsProductListValidAsync(orderModel) == false)
            {
                return BadRequest($"Products not found: one of the ids {orderModel.OrderProductIds} does not exist");
            }

            if (order.Products != null)
            {
                order.Products.Clear();
            }

            var totalPrice = await _dbContext.Products
                .Where(p => orderModel.OrderProductIds.Contains(p.Id))
                .Select(p => p.Price)
                .SumAsync();

            var products = await _dbContext.Products
                .Where(p => orderModel.OrderProductIds.Contains(p.Id))
                .ToListAsync();


            order.UserId = orderModel.UserId;
            order.TotalPrice = totalPrice;
            order.Products = products;

            _dbContext.Orders
                .Update(order);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToDetailModel(order));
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

        private async Task<bool> IsUserValidAsync(OrderModel model)
        {
            var user = await _dbContext.Users
                .Where(u => u.Id == model.UserId)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return false;
            }
            return true;
        }
        private async Task<bool> IsProductListValidAsync(OrderModel model)
        {
            if (model.OrderProductIds == null)
            {
                return false;
            }
            var allIds = await _dbContext.Products
                .Select(p => p.Id).ToListAsync();

            foreach (var id in model.OrderProductIds)
            {
                if (!allIds.Contains(id))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
