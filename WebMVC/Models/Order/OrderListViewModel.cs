namespace WebMVC.Models.Order;

public class OrderListViewModel
{
    public IEnumerable<OrderDetailViewModel> Orders { get; set; }
}