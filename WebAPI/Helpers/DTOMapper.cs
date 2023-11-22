using DataAccessLayer.Models;
using WebAPI.Models;

namespace WebAPI.Helpers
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

        public static OrderDetailModel? MapToDetailOrder(Order o)
        {
            if (o.Products == null)
            {
                return null;
            }
            return new OrderDetailModel
            {
                Id = o.Id,
                UserId = o.UserId,
                TotalPrice = o.TotalPrice,
                OrderProductIds = o.Products.Select(p => p.Id).ToList(),
                OrderProductNames = o.Products.Select(p => p.Name).ToList(),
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
