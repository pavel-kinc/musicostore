using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Category;

public class CategoryCreateViewModel
{
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }
}