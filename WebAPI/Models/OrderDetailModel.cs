using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class OrderDetailModel
    {
        public required int Id { get; set; }
        public int UserId { get; set; }
        public required int TotalPrice { get; set; }
        public IEnumerable<int>? OrderProductIds { get; set; }
        public IEnumerable<string>? OrderProductNames { get; set; }

    }
}
