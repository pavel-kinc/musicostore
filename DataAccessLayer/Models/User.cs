using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class User : BaseEntity
    {
        [MinLength(1)] [MaxLength(20)]
        public required string Username { get; set; }
        [MinLength(1)] [MaxLength(20)]
        public string? Password { get; set; }
        public string Address { get; set; } = "";
        public virtual IEnumerable<Order>? Orders { get; set; }
    }
}