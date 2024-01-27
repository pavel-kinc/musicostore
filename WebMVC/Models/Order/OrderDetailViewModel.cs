using DataAccessLayer.Models;

namespace WebMVC.Models.Order;

public class OrderDetailViewModel
{
    public required int Id { get; set; }
    public required int UserId { get; set; }
    public required double TotalPrice { get; set; }
    public required string Address { get; set; }
    public required DateTime Created { get; set; }
    public required OrderStatusEnum Status { get; set; }
    public IEnumerable<OrderProductDetailViewModel>? OrderProducts { get; set; }
}