using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLayer.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime Created { get; set; }
        public OrderStatusEnum Status { get; set; }
        public string Address { get; set; } = "";
        public double TotalPrice => OrderProducts?.Sum(op => op.Amount * op.ProductPrice) ?? 0;
        public ICollection<OrderProductDTO>? OrderProducts { get; set; }
    }
}