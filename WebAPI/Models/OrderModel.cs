using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderModel
    {
        public int UserId { get; set; }
        public required double TotalPrice { get; set; }
        public ICollection<int>? OrderProductIds { get; set; }

    }
}
