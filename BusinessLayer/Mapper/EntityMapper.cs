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
    public static Manufacturer MapToManufacturerEntity(this ManufacturerRequestDTO man, Manufacturer? manEntity = null)
    {
        //name is required
        manEntity ??= new Manufacturer
        {
            Name = "",
        };
        manEntity.Name = man.Name;
        return manEntity;
    }

    //not sure if category update should create new entity
    public static Category? MapToCategoryEntity(this CategoryRequestDTO cat, Category? catEntity)
    {
        //name is required
        catEntity ??= new Category
        {
            Name = "",
        };
        catEntity.Name = cat.Name;
        return catEntity;
    }
    //perhaps send even old entity and if null, map the old one?
    public static Product? MapToProductEntity(this ProductDTO model, Product? productEntity, List<Category>? categories)
    {
        productEntity ??= new Product { Name = "", Price = 0, Stock = 0, IsPublished = true};

        productEntity.Name = model.Name;
        productEntity.Price = model.Price;
        productEntity.Stock = model.Stock;
        productEntity.Description = model.Description;
        productEntity.Image = model.Image;
        productEntity.Categories = categories;
        productEntity.IsPublished = model.IsPublished;
        productEntity.ManufacturerId = model.ManufacturerId;
        productEntity.PrimaryCategoryId = model.PrimaryCategoryId;

        return productEntity;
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