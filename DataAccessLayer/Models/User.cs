using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Models
{
    public class User : BaseEntity
    {
        [MinLength(1)] [MaxLength(20)]
        public required string Username { get; set; }
        [MinLength(1)] [MaxLength(20)]
        public string? Password { get; set; }
        public virtual IEnumerable<Order>? Orders { get; set; }
    }
}