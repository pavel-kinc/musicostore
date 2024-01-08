namespace BusinessLayer.DTOs;

public class OrderProductDTO
{
    public int ProductId { get; set; }
    public ProductDetailDTO? Product { get; set; }
    public int Amount { get; set; }
    public double ProductPrice { get; set; }
}