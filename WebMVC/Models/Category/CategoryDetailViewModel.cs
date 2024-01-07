using WebMVC.Models.Product;

namespace WebMVC.Models.Category;

public class CategoryDetailViewModel
{
    public required int Id { get; set; }
    public required string Name { get; set; }

    public List<ProductDetailViewModel>? AssociatedProducts { get; set; }
}