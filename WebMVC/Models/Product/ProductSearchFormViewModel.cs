namespace WebMVC.Models.Product;

public class ProductSearchFormViewModel
{
    public string? Name { get; set; }

    public double? LowerPrice { get; set; }
    public double? HigherPrice { get; set; }

    public string? Description { get; set; }

    public bool IsPublished { get; set; } = true;

    public string? ManufacturerName { get; set; }

    public string? CategoryName { get; set; }
}