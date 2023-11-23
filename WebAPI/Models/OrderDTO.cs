using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public double TotalPrice => OrderProducts?.Sum(op => op.Amount* op.ProductPrice) ?? 0;
        public ICollection<OrderProductDTO>? OrderProducts { get; set;}
    }
}
