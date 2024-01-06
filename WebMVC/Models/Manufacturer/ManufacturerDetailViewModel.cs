using WebMVC.Models.Product;

namespace WebMVC.Models.Manufacturer;

public class ManufacturerDetailViewModel
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public List<ProductDetailViewModel>? AssociatedProducts { get; set; }
}