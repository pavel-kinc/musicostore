using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderDetailModel
    {
        public required int Id { get; set; }
        public int UserId { get; set; }
        public required double TotalPrice { get; set; }
        public ICollection<int>? OrderProductIds { get; set; }
        public ICollection<string>? OrderProductNames { get; set; }

    }
}
