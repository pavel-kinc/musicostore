using WebMVC.Models.Product;

namespace WebMVC.Models.Category;

public class CategoryDetailViewModel
{
    public int CategoryId { get; set; }
    
    public string Name { get; set; }

    public List<ProductDetailViewModel> AssociatedProducts { get; set; }
    
    public required DateTimeOffset Created { get; set; }
}