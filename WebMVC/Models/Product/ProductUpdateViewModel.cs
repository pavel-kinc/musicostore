using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Product;

public class ProductUpdateViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public double Price { get; set; }

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; } = "";

    public string? Image { get; set; }

    [Required(ErrorMessage = "Stock is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be non-negative")]
    public int Stock { get; set; }

    [Display(Name = "Published")]
    public bool IsPublished { get; set; }

    [Required(ErrorMessage = "Manufacturer is required")]
    [Display(Name = "Manufacturer")]
    public int ManufacturerId { get; set; }

    [Display(Name = "Category")]
    [Required(ErrorMessage = "Category is required")]
    public List<int>? CategoryIds { get; set; }

    [Display(Name = "PrimaryCategory")]
    [Range(0, 100, ErrorMessage = "Must be index of category")]
    public int? PrimaryCategoryId { get; set; }

    public List<SelectListItem>? ManufacturerOptions { get; set; }
    public List<SelectListItem>? CategoryOptions { get; set; }
}