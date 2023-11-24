using DataAccessLayer.Models;
using BusinessLayer.DTOs;

namespace BusinessLayer.Mapper;

public class EntityMapper
{
    public static User MapToUser(UserPasswordDTO model)
    {
        return new User
        {
            Username = model.Username,
            Password = model.Password,
        };
    }
}