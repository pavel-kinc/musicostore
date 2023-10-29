using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderModel
    {
        public int UserId { get; set; }
        public required int TotalPrice { get; set; }
        public IEnumerable<int>? OrderProductIds { get; set; }

    }
}
