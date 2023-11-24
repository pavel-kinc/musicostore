using DataAccessLayer.Models;
using BusinessLayer.DTOs;

namespace BusinessLayer.Mapper
{
    public static class DTOMapper
    {
        public static CategoryDTO MapToCategory(Category a)
        {
            return new CategoryDTO
            {
                Id = a.Id,
                Name = a.Name,
            };
        }

        public static ManufacturerDTO MapToManufacturer(Manufacturer a)
        {
            return new ManufacturerDTO
            {
                Id = a.Id,
                Name = a.Name,
            };
        }

        public static ProductDetailModel? MapToDetailProduct(Product a)
        {
            if (a.Categories == null || a.Manufacturer == null)
            {
                return null;
            }
            return new ProductDetailModel
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                Description = a.Description,
                CategoryIds = a.Categories.Select(pc => pc.Id).ToList(),
                CategoryNames = a.Categories.Select(pc => pc.Name).ToList(),
                ManufacturerId = a.Manufacturer.Id,
                ManufacturerName = a.Manufacturer.Name,
            };
        }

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
