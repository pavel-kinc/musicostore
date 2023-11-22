namespace DataAccessLayer.Models;

public class OrderProductDetailDTO
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Amount { get; set; }
    public double ProductPrice { get; set; }
}