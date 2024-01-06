using DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLayer.DTOs
{
    public class ProductDTO
    {
        public required string Name { get; set; }
        public required double Price { get; set; }
        public required int Stock { get; set; }
        public bool IsPublished { get; set; } = true;
        public string? Description { get; set; }
        public IEnumerable<int>? CategoryIds { get; set; }
        public int ManufacturerId { get; set; }
<<<<<<< HEAD

        public int? PrimaryCategoryId { get; set; }

=======
>>>>>>> ML-3-MVC-Models-Controllers
    }
}
