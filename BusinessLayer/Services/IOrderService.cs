using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface IOrderService : IBaseService
    {
        public Task<List<OrderDTO>> GetOrdersAsync();

        public Task<OrderDTO?> GetOrderAsync(int orderId);

        public Task<(OrderDTO?, ResponseEnum)> CreateOrderAsync(OrderCreateDTO orderCreateDTO);

        public Task<(OrderDTO?, ResponseEnum)> UpdateOrderAsync(int orderId, OrderCreateDTO orderCreateDTO);

        public Task<ResponseEnum> DeleteOrderAsync(int orderId);
    }
}
