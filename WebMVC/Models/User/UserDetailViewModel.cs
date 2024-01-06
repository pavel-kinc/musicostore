using WebMVC.Models.Product;

namespace WebMVC.Models.Category;

public class UserDetailViewModel
{
    public required string Name { get; set; }

    public required string Email { get; set; }

    public List<ProductDetailViewModel>? AssociatedProducts { get; set; }
}