namespace WebMVC.Models.Product;

public class ProductListViewModel
{
    public List<ProductDetailViewModel> Products { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}