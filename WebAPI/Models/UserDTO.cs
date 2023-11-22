using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPI.Models;

public class UserDTO
{
    [BindRequired] 
    public required string Username { get; set; }
}