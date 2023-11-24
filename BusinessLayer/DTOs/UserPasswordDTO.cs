using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPI.Models;

public class UserPasswordDTO : UserDTO
{
    [BindRequired]
    public required string Password { get; set; }
}