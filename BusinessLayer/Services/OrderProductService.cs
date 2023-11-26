using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class OrderProductService : BaseService, IOrderProductService
    {
        private readonly SeminarDbContext _dbContext;

        public OrderProductService(SeminarDbContext dBContext) : base(dBContext)
        {
            _dbContext = dBContext;
        }

        public Task<(OrderProductDTO?, ResponseEnum)> CreateOrderProductAsync(OrderProductCreateDTO orderProductCreateDTO)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseEnum> DeleteOrderProductAsync(int orderId, int productId)
        {
            throw new NotImplementedException();
        }

        public Task<OrderProductDTO?> GetOrderProductAsync(int orderId, int productId)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderProductDTO>> GetOrdersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<(OrderProductDTO?, ResponseEnum)> UpdateOrderProductAsync(int orderId, int productId, OrderProductCreateDTO orderProductCreateDTO)
        {
            throw new NotImplementedException();
        }
    }
}
