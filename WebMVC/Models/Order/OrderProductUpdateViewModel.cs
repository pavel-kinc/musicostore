using System.ComponentModel.DataAnnotations;
using WebMVC.Models.Product;

namespace WebMVC.Models.Order;

public class OrderProductUpdateViewModel
{
    public required int ProductId { get; set; }
    public required string ProductName { get; set; }
    public required int Amount { get; set; }
    public required double ProductPrice { get; set; } = 0;
}