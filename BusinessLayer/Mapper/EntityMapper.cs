using DataAccessLayer.Models;
using BusinessLayer.DTOs;

namespace BusinessLayer.Mapper;

public static class EntityMapper
{
    public static User MapToUser(UserPasswordDTO model)
    {
        return new User
        {
            Username = model.Username,
            Password = model.Password,
        };
    }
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
}