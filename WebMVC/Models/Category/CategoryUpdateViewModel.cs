using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Category;

public class CategoryUpdateViewModel
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }
}