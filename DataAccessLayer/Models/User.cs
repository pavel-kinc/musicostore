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
        [MinLength(5)] [MaxLength(20)] public required string Username { get; set; }

        public virtual IEnumerable<Order>? Orders { get; set; }
    }
}