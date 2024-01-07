using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Models.Order;

public class OrderUpdateViewModel
{
    public IEnumerable<OrderProductDetailViewModel>? OrderProducts { get; set; }
}