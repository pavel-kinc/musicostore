namespace BusinessLayer.DTOs;

public class OrderProductCreateDTO
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public double ProductPrice { get; set; }
    public int Amount { get; set; }
}