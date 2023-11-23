using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPI.Models;

public class CategoryDTO
{
    public required int Id { get; set; }
    public required string Name { get; set; }

}