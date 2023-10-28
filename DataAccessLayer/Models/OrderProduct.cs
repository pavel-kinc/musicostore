namespace DataAccessLayer.Models;

public class OrderProduct
{
    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Amount { get; set; } = 0;
}