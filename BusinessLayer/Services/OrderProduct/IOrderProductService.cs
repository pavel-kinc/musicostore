using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services.OrderProduct
{
    public interface IOrderProductService : IBaseService
    {
        public Task<List<OrderProductDetailDTO>> GetProductOrdersAsync();

        public Task<OrderProductDetailDTO?> GetOrderProductAsync(int orderId, int productId);

        public Task<(OrderProductDetailDTO?, ResponseEnum)> CreateOrderProductAsync(OrderProductCreateDTO orderProductCreateDTO);

        public Task<(OrderProductDetailDTO?, ResponseEnum)> UpdateOrderProductAsync(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO);

        public Task<ResponseEnum> DeleteOrderProductAsync(int orderId, int productId);
    }
}
