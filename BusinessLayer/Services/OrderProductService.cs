using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;

namespace BusinessLayer.Services
{
    public class OrderProductService : BaseService, IOrderProductService
    {
        private readonly SeminarDbContext _dbContext;

        public OrderProductService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<List<OrderProductDetailDTO>> GetProductOrdersAsync()
        {
            var orderProducts = await _dbContext.OrderProducts
                .Include(op => op.Product)
                .ToListAsync();

            var orderProductDTOs = orderProducts
                .Select(op => MapToOrderProductDetailDTO(op))
                .ToList();

            return orderProductDTOs;
        }
        public async Task<OrderProductDetailDTO?> GetOrderProductAsync(int orderId, int productId)
        {
            var orderProduct = await _dbContext.OrderProducts
                .Include(op => op.Product)
                .Where(op => op.OrderId == orderId && op.ProductId == productId)
                .FirstOrDefaultAsync();

            if (orderProduct == null)
            {
                return null;
            }

            return MapToOrderProductDetailDTO(orderProduct);
        }

        public async Task<(OrderProductDetailDTO?, ResponseEnum)> CreateOrderProductAsync(OrderProductCreateDTO orderProductCreateDTO)
        {
            var order = await _dbContext.Orders.FindAsync(orderProductCreateDTO.OrderId);
            var product = await _dbContext.Products.FindAsync(orderProductCreateDTO.ProductId);

            if (order == null || product == null)
            {
                return (null, ResponseEnum.NotFound);
            }

            var existingOrderProduct = await _dbContext.OrderProducts
                .FirstOrDefaultAsync(op => op.OrderId == orderProductCreateDTO.OrderId && op.ProductId == orderProductCreateDTO.ProductId);

            if (existingOrderProduct != null)
            {
                return (null, ResponseEnum.BadRequest);
            }

            var orderProduct = orderProductCreateDTO.MapToOrderProductEntity();
            orderProduct.ProductPrice = product.Price;

            // Add the new OrderProduct to the database
            _dbContext.OrderProducts.Add(orderProduct);
            await _dbContext.SaveChangesAsync();

            return (MapToOrderProductDetailDTO(orderProduct), ResponseEnum.Ok);
        }
        public async Task<(OrderProductDetailDTO?, ResponseEnum)> UpdateOrderProductAsync(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO)
        {
            var order = await _dbContext.Orders.FindAsync(orderProductCreateDTO.OrderId);
            var product = await _dbContext.Products.FindAsync(orderProductCreateDTO.ProductId);

            if (order == null || product == null)
            {
                return (null, ResponseEnum.NotFound);
            }

            var orderProduct = await _dbContext.OrderProducts
                .FirstOrDefaultAsync(op => op.OrderId == orderProductCreateDTO.OrderId && op.ProductId == orderProductCreateDTO.ProductId);

            if (orderProduct == null)
            {
                return (null, ResponseEnum.NotFound);
            }

            orderProduct.OrderId = orderProductCreateDTO.OrderId;
            orderProduct.ProductId = orderProductCreateDTO.ProductId;
            orderProduct.ProductPrice = orderProduct.Product!.Price;
            orderProduct.Amount = orderProductCreateDTO.Amount;

            _dbContext.OrderProducts.Update(orderProduct);
            await _dbContext.SaveChangesAsync();

            return (MapToOrderProductDetailDTO(orderProduct), ResponseEnum.Ok);
        }

        public async Task<ResponseEnum> DeleteOrderProductAsync(int orderId, int productId)
        {
            var orderProduct = await _dbContext.OrderProducts
                .Where(op => op.OrderId == orderId && op.ProductId == productId)
                .FirstOrDefaultAsync();

            if (orderProduct == null)
            {
                return ResponseEnum.NotFound;
            }

            _dbContext.OrderProducts.Remove(orderProduct);
            await _dbContext.SaveChangesAsync();

            return ResponseEnum.Ok;
        }
    }
}
