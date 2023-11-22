using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using WebAPI.Models;
using static WebAPI.Helpers.DTOMapper;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderProductController : Controller
    {
        private readonly SeminarDbContext _dbContext;

        public OrderProductController(SeminarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> Read()
        {
            var orderProducts = await _dbContext.OrderProducts
                .Include(op => op.Product)
                .ToListAsync();

            var orderProductDTOs = orderProducts
                .Select(op => MapToOrderProductDetailDTO(op))
                .ToList();

            return Ok(orderProductDTOs);
        }

        [HttpGet]
        [Route("get")]
        public async Task<IActionResult> Get(int orderId, int productId)
        {
            var orderProduct = await _dbContext.OrderProducts
                .Include(op => op.Product)
                .Where(op => op.OrderId == orderId && op.ProductId == productId)
                .FirstOrDefaultAsync();

            if (orderProduct == null)
            {
                return NotFound($"OrderProduct not found for OrderId {orderId} and ProductId {productId}");
            }

            return Ok(MapToOrderProductDetailDTO(orderProduct));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(OrderProductCreateDTO orderProductCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _dbContext.Orders.FindAsync(orderProductCreateDTO.OrderId);
            var product = await _dbContext.Products.FindAsync(orderProductCreateDTO.ProductId);

            if (order == null || product == null)
            {
                return NotFound("Order or Product not found");
            }

            var existingOrderProduct = await _dbContext.OrderProducts
                .FirstOrDefaultAsync(op => op.OrderId == orderProductCreateDTO.OrderId && op.ProductId == orderProductCreateDTO.ProductId);

            if (existingOrderProduct != null)
            {
                return Conflict("OrderProduct already exists");
            }

            var orderProduct = new OrderProduct
            {
                OrderId = orderProductCreateDTO.OrderId,
                ProductId = orderProductCreateDTO.ProductId,
                ProductPrice = orderProductCreateDTO.ProductPrice,
                Amount = orderProductCreateDTO.Amount
            };

            // Add the new OrderProduct to the database
            _dbContext.OrderProducts.Add(orderProduct);
            await _dbContext.SaveChangesAsync();

            return Ok(MapToOrderProductDetailDTO(orderProduct));
        }

        [HttpPut]
        [Route("update")]
        public async Task<IActionResult> Update(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _dbContext.Orders.FindAsync(orderProductCreateDTO.OrderId);
            var product = await _dbContext.Products.FindAsync(orderProductCreateDTO.ProductId);

            if (order == null || product == null)
            {
                return NotFound("Order or Product not found");
            }

            var orderProduct = await _dbContext.OrderProducts
                .FirstOrDefaultAsync(op => op.OrderId == orderProductCreateDTO.OrderId && op.ProductId == orderProductCreateDTO.ProductId);

            if (orderProduct == null)
            {
                return NotFound("OrderProduct not found");
            }

            orderProduct.OrderId = orderProductCreateDTO.OrderId;
            orderProduct.ProductId = orderProductCreateDTO.ProductId;
            orderProduct.ProductPrice = orderProductCreateDTO.ProductPrice;
            orderProduct.Amount = orderProductCreateDTO.Amount;

            _dbContext.OrderProducts.Update(orderProduct);
            await _dbContext.SaveChangesAsync();

            return Ok(MapToOrderProductDetailDTO(orderProduct));
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<IActionResult> Delete(int orderId, int productId)
        {
            var orderProduct = await _dbContext.OrderProducts
                .Where(op => op.OrderId == orderId && op.ProductId == productId)
                .FirstOrDefaultAsync();

            if (orderProduct == null)
            {
                return NotFound($"OrderProduct not found for OrderId {orderId} and ProductId {productId}");
            }

            _dbContext.OrderProducts.Remove(orderProduct);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        //}

        //private static User MapToUser(UserDTO model)
        //{

        //}

        //private static UserDTO MapToUserDTO(User user)
        //{

        //}
    }
}