using WebMVC.Models.Product;

namespace WebMVC.Models.Order;

public class OrderProductDetailViewModel
{
    public required int ProductId { get; set; }
    public required ProductDetailViewModel Product { get; set; }
    public required int Amount { get; set; }
    public required double ProductPrice { get; set; }
}