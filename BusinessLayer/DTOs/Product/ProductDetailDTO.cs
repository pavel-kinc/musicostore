namespace BusinessLayer.DTOs
{
    public class ProductDetailDTO
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required double Price { get; set; }
        public string? Description { get; set; }
<<<<<<< HEAD

        public bool IsPublished { get; set; }

        public IEnumerable<CategoryDTO>? Categories { get; set; }

        public CategoryDTO? PrimaryCategory { get; set; }

        public ManufacturerDTO? Manufacturer { get; set; }

=======
        public IEnumerable<int>? CategoryIds { get; set; }
        public IEnumerable<string>? CategoryNames { get; set; }
        public int? ManufacturerId { get; set; }
        public string? ManufacturerName { get; set; }
>>>>>>> ML-3-MVC-Models-Controllers
    }
}
