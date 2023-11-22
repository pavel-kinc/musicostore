using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPI.Models;

public class UserResponseDTO : UserDTO
{
    [BindRequired]
    public required int Id { get; set; }
}