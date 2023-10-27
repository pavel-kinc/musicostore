using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class ProductModel
    {
        public required string Name { get; set; }

        public required double Price { get; set; }
        public int ProductCategoryId { get; set; }

        public int ManufacturerId { get; set; }

        //public virtual IEnumerable<Order>? Orders { get; set; }

    }
}
