using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Order;

public class OrderUpdateViewModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public double TotalPrice { get; set; }
    public string Address { get; set; } = "";
    public OrderStatusEnum Status { get; set; }
    public List<OrderProductUpdateViewModel>? OrderProducts { get; set; }
    public List<int> DeletedOrderProducts = new List<int>();
}