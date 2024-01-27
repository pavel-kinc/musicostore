using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using static BusinessLayer.Mapper.DTOMapper;
using static BusinessLayer.Mapper.EntityMapper;

namespace BusinessLayer.Services.Order
{
    public class OrderService : BaseService, IOrderService
    {
        private readonly SeminarDbContext _dbContext;

        public OrderService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<List<OrderDTO>> GetOrdersAsync()
        {
            var orders = await _dbContext.Orders
                .Select(o => MapToOrderDTO(o))
                .ToListAsync();

            return orders;
        }

        public async Task<OrderDTO?> GetOrderAsync(int orderId)
        {
            var order = await _dbContext.Orders
                .Where(o => o.Id == orderId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return null;
            }

            return MapToOrderDTO(order);
        }

        public async Task<OrderDTO?> GetOpenOrderForUserAsync(int userId)
        {
            var order = await _dbContext.Orders
                .Where(o => o.UserId == userId && o.Status == OrderStatusEnum.Opened)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return null;
            }

            return MapToOrderDTO(order);
        }

        public async Task<(OrderDTO?, ResponseEnum)> CreateOrderAsync(OrderCreateDTO orderCreateDTO)
        {
            if (await IsUserValidAsync(orderCreateDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            var order = orderCreateDTO.MapToOrderEntity();

            if (order == null)
            {
                return (null, ResponseEnum.BadRequest);
            }

            _dbContext.Orders.Add(order);

            await _dbContext.SaveChangesAsync();

            return (MapToOrderDTO(order), ResponseEnum.Ok);
        }

        public async Task<(OrderDTO?, ResponseEnum)> UpdateOrderAsync(int orderId, OrderCreateDTO orderCreateDTO)
        {
            var order = await _dbContext.Orders
                .Where(o => o.Id == orderId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return (null, ResponseEnum.NotFound);
            }

            if (await IsUserValidAsync(orderCreateDTO) == false)
            {
                return (null, ResponseEnum.Invalid);
            }

            order.UserId = orderCreateDTO.UserId;

            _dbContext.Orders
                .Update(order);

            await _dbContext.SaveChangesAsync();

            return (MapToOrderDTO(order), ResponseEnum.Ok);
        }

        public async Task<ResponseEnum> SetStatusAndAddressOrderAsync(int orderId, OrderStatusEnum status, string address)
        {
            var order = await _dbContext.Orders
                .Where(o => o.Id == orderId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ResponseEnum.NotFound;
            }

            order.Status = status;
            order.Address = address;

            _dbContext.Orders
                .Update(order);

            await _dbContext.SaveChangesAsync();

            return ResponseEnum.Ok;
        }

        public async Task<ResponseEnum> DeleteOrderAsync(int orderId)
        {
            var order = await _dbContext.Orders
                .Where(o => o.Id == orderId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ResponseEnum.NotFound;
            }

            try
            {
                if (order.OrderProducts != null)
                {
                    _dbContext.OrderProducts.RemoveRange(order.OrderProducts);
                }

                _dbContext.Orders
                    .Remove(order);
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return ResponseEnum.BadRequest;
            }

            return ResponseEnum.Ok;
        }

        private async Task<bool> IsUserValidAsync(OrderCreateDTO orderCreateDTO)
        {
            var user = await _dbContext.UserProfiles
                .Where(u => u.Id == orderCreateDTO.UserId)
                .FirstOrDefaultAsync();

            return user != null;
        }
    }
}