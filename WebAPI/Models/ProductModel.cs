using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class ProductModel
    {
        public required int Id { get; set; }
        public required string Name { get; set; }

        public required double Price { get; set; }
        public required int Stock { get; set; }

        public string? Description { get; set; }
        public IEnumerable<int>? CategoryIds { get; set; }

        public int ManufacturerId { get; set; }

    }
}
