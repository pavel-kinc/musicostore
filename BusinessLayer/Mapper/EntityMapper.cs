using DataAccessLayer.Models;
using BusinessLayer.DTOs;

namespace BusinessLayer.Mapper;

public static class EntityMapper
{
    public static User MapToUserEntity(this UserPasswordDTO model)
    {
        return new User
        {
            Username = model.Username,
            Password = model.Password,
        };
    }
    
    public static User MapToUserEntity(this UserPasswordDTO model, int userId)
    {
        return new User
        {
            Id = userId,
            Username = model.Username,
            Password = model.Password,
        };
    }
    //not sure if manufacturer update should create new entity
    public static Manufacturer? MapToManufacturerEntity(this ManufacturerDTO man, bool create)
    {
        var manufacturer = new Manufacturer
        {
            Name = man.Name,
        };
        if (!create)
        {
            if (man.Id == null)
            {
                return null;
            }
            manufacturer.Id= (int)man.Id;
        }
        return manufacturer;
    }

    //not sure if category update should create new entity
    public static Category? MapToCategoryEntity(this CategoryDTO cat, bool create)
    {
        var category = new Category
        {
            Name = cat.Name,
        };
        if (!create)
        {
            if (cat.Id == null)
            {
                return null;
            }
            category.Id = (int)cat.Id;
        }
        return category;
    }
    //perhaps send even old entity and if null, map the old one?
    public static Product? MapToProductEntity(this ProductDTO model, int? id, List<Category> categories)
    {

        var product = new Product
        {
            Name = model.Name,
            Price = model.Price,
            Stock = model.Stock,
            Description = model.Description,
            Categories = categories,
            IsPublished = model.IsPublished,
            ManufacturerId = model.ManufacturerId,
        };
        if (id != null)
        {
            product.Id = (int)id;
        }
        return product;
    }

    public static Order? MapToOrderEntity(this OrderCreateDTO orderCreateDTO)
    {
        return new Order() { UserId = orderCreateDTO.UserId };
    }

    public static OrderProduct MapToOrderProductEntity(this OrderProductCreateDTO orderProductCreateDTO)
    {
        return new OrderProduct
        {
            OrderId = orderProductCreateDTO.OrderId,
            ProductId = orderProductCreateDTO.ProductId,
            ProductPrice = orderProductCreateDTO.ProductPrice,
            Amount = orderProductCreateDTO.Amount
        };
    }
}