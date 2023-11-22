using DataAccessLayer.Models;
using WebAPI.Models;

namespace WebAPI.Helpers;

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