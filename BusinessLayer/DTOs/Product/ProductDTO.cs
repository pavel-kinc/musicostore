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
        public string? Image { get; set; }
        public IEnumerable<int>? CategoryIds { get; set; }
        public int ManufacturerId { get; set; }
        public int? PrimaryCategoryId { get; set; }
    }
}
