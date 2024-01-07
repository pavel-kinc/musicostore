namespace WebMVC.Models.Product;

public class ProductListViewModel
{
    public List<ProductSummaryViewModel> Products { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }

    public ProductSearchFormViewModel SearchForm { get; set; }
}