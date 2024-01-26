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

        public static CategoryDetailDTO MapToDetailCategory(Category a)
        {
            return new CategoryDetailDTO
            {
                Id = a.Id,
                Name = a.Name,
                Products = a.Products != null ? a.Products.Select(MapToSummaryProduct).ToList() : new List<ProductSummaryDTO>(),
            };
        }

        public static ManufacturerDetailDTO MapToDetailManufacturer(Manufacturer a)
        {
            return new ManufacturerDetailDTO
            {
                Id = a.Id,
                Name = a.Name,
                Products = a.Products != null ? a.Products.Select(MapToSummaryProduct).ToList() : new List<ProductSummaryDTO>(),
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
                Stock = a.Stock,
                Description = a.Description,
                Image = a.Image,
                IsPublished = a.IsPublished,
                Categories = a.Categories != null ? a.Categories.Select(MapToCategory).ToList() : new List<CategoryDTO>(),
                Manufacturer = a.Manufacturer != null ? MapToManufacturer(a.Manufacturer) : null,
                PrimaryCategory = a.PrimaryCategoryId != null && a.Categories != null ? MapToCategory(a.Categories.ToList().ElementAt((int)a.PrimaryCategoryId)) : null,
            };
        }

        public static ProductSummaryDTO MapToSummaryProduct(Product a)
        {
            return new ProductSummaryDTO
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                Stock = a.Stock,
                IsPublished = a.IsPublished,
                PrimaryCategory =a.PrimaryCategoryId != null && a.Categories != null ? 
                a.Categories.ToList().ElementAt((int)a.PrimaryCategoryId).Name : "No category",
                Manufacturer = a.Manufacturer != null ? a.Manufacturer.Name : "No manufacturer",
            };
        }

        public static OrderDTO MapToOrderDTO(Order o)
        {
            return new OrderDTO
            {
                Id = o.Id,
                UserId = o.UserId,
                Created = o.Created,
                Status = o.Status,
                Address = o.Address,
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
