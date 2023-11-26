using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public interface IOrderService : IBaseService
    {
        public Task<List<OrderDTO>> GetOrdersAsync();

        public Task<OrderDTO?> GetOrderAsync(int orderId);

        public Task<(OrderDTO?, ResponseEnum)> CreateOrderAsync(OrderCreateDTO orderCreateDTO);

        public Task<(OrderDTO?, ResponseEnum)> UpdateOrderAsync(OrderCreateDTO orderCreateDTO);

        public Task<ResponseEnum> DeleteOrderByIdAsync(int orderId);
    }
}
