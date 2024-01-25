using BusinessLayer.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Product;

public class ProductSearchFormViewModel
{
    public string? Name { get; set; }

    public double? LowerPrice { get; set; }
    public double? HigherPrice { get; set; }

    public string? Description { get; set; }

    public bool IsPublished { get; set; } = true;

    public string ManufacturerNames { get; set; } = "[]";

    public string CategoryNames { get; set; } = "[]";

    public List<ManufacturerDTO>? ManufacturerOptions { get; set; }
    public List<CategoryDTO>? CategoryOptions { get; set; }
}