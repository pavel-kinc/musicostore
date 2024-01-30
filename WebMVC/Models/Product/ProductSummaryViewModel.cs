namespace WebMVC.Models.Product;

public class ProductSummaryViewModel
{
    public required int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
    public bool IsPublished { get; set; }
    public string PrimaryCategory { get; set; }

    public string Manufacturer { get; set; }
}