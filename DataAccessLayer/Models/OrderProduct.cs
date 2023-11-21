namespace DataAccessLayer.Models;

public class OrderProduct
{
    public required int OrderId { get; set; }
    public required int ProductId { get; set; }
    public required int Amount { get; set; }
    public required double ProductPrice { get; set; }
}