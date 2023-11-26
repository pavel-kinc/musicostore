using DataAccessLayer.Models;
using WebAPI.Models;

namespace WebAPI.Helpers
{
    public static class DTOMapper
    {
        public static OrderDTO? MapToOrderDTO(Order o)
        {
            return new OrderDTO
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderProducts = o.OrderProducts?.Select(op => MapToOrderProductDTO(op)).ToList(),
            };
        }

        public static OrderProductDTO MapToOrderProductDTO(OrderProduct orderProduct)
        {
            return new OrderProductDTO
            {
                ProductId = orderProduct.ProductId,
                ProductName = orderProduct.Product?.Name,
                Amount = orderProduct.Amount,
                ProductPrice = orderProduct.ProductPrice,
            };
        }

        public static OrderProductDetailDTO MapToOrderProductDetailDTO(OrderProduct orderProduct)
        {
            return new OrderProductDetailDTO
            {
                OrderId = orderProduct.OrderId,
                ProductId = orderProduct.ProductId,
                ProductName = orderProduct.Product?.Name,
                Amount = orderProduct.Amount,
                ProductPrice = orderProduct.ProductPrice,
            };
        }

        public static UserResponseDTO MapToUserResponseDTO(User user)
        {
            return new UserResponseDTO
            {
                Id = user.Id,
                Username = user.Username,
            };
        }
    }
}
