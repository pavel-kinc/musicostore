using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public interface IOrderProductService : IBaseService
    {
        public Task<List<OrderProductDTO>> GetOrdersAsync();

        public Task<OrderProductDTO?> GetOrderProductAsync(int orderId, int productId);

        public Task<(OrderProductDTO?, ResponseEnum)> CreateOrderProductAsync(OrderProductCreateDTO orderProductCreateDTO);

        public Task<(OrderProductDTO?, ResponseEnum)> UpdateOrderProductAsync(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO);

        public Task<ResponseEnum> DeleteOrderProductAsync(int orderId, int productId);
    }
}
