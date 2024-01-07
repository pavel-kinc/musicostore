using WebMVC.Models.Product;

namespace WebMVC.Models
{
    public class ProductsSectionViewModel
    {
        public List<ProductSummaryViewModel>? Products { get; set; }

        public string Keyword { get; set; } = "";
    }
}