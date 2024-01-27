using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using DataAccessLayer.Models;

namespace BusinessLayer.Services.Order
{
    public interface IOrderService : IBaseService
    {
        public Task<List<OrderDTO>> GetOrdersAsync();

        public Task<OrderDTO?> GetOrderAsync(int orderId);

        public Task<OrderDTO?> GetOpenOrderForUserAsync(int userId);

        public Task<(OrderDTO?, ResponseEnum)> CreateOrderAsync(OrderCreateDTO orderCreateDTO);

        public Task<(OrderDTO?, ResponseEnum)> UpdateOrderAsync(int orderId, OrderCreateDTO orderCreateDTO);

        public Task<ResponseEnum> SetStatusAndAddressOrderAsync(int orderId, OrderStatusEnum status, string address);

        public Task<ResponseEnum> DeleteOrderAsync(int orderId);
    }
}
