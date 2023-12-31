namespace WebMVC.Models.Product;

public class ProductDetailViewModel
{
    public int ProductId { get; set; }
    
    public string Name { get; set; }

    public double Price { get; set; }

    public string Description { get; set; }

    public int Stock { get; set; }

    public bool IsPublished { get; set; }

    public string ManufacturerName { get; set; }

    public List<string> CategoryNames { get; set; }
}