using WebMVC.Models.Product;

namespace WebMVC.Models
{
    public class ProductsSectionViewModel
    {
        public List<ProductDetailViewModel>? AssociatedProducts { get; set; }

        public string Keyword { get; set; } = "";
    }
}