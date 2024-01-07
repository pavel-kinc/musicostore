using DataAccessLayer.Models;
using BusinessLayer.DTOs;
using System.Linq;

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
                IsPublished = a.IsPublished,
                Categories = a.Categories != null ? a.Categories.Select(MapToCategory).ToList() : new List<CategoryDTO>(),
                Manufacturer = a.Manufacturer != null ? MapToManufacturer(a.Manufacturer) : null,
                PrimaryCategory = a.PrimaryCategoryId != null && a.Categories != null ? MapToCategory(a.Categories.ToList().ElementAt((int)a.PrimaryCategoryId)) : null,
            };
        }

        public static OrderDTO MapToOrderDTO(Order o)
        {
            return new OrderDTO
            {
                Id = o.Id,
                UserId = o.UserId,
                Created = o.Created,
                OrderProducts = o.OrderProducts?.Select(op => MapToOrderProductDTO(op)).ToList(),
            };
        }

        public static OrderProductDTO MapToOrderProductDTO(OrderProduct orderProduct)
        {
            return new OrderProductDTO
            {
                ProductId = orderProduct.ProductId,
                Product = MapToDetailProduct(orderProduct.Product!),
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
        public static UserResponseDTO MapToUserResponseDTO(LocalIdentityUser user)
        {
            return new UserResponseDTO
            {
                Id = user.UserId,
                Username = user.Email!,
            };
        }
    }
}
