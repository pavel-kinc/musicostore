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

        public static ProductDetailDTO MapToDetailProduct(Product a)
        {
            return new ProductDetailDTO
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                Description = a.Description,
                CategoryIds = a.Categories != null ? a.Categories.Select(pc => pc.Id).ToList() : new List<int>(),
                CategoryNames = a.Categories != null ? a.Categories.Select(pc => pc.Name).ToList() : new List<string>(),
                ManufacturerId = a.Manufacturer != null ? a.Manufacturer.Id: null,
                ManufacturerName = a.Manufacturer != null ? a.Manufacturer.Name : "",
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
