namespace BusinessLayer.DTOs
{
    public class ProductDetailDTO
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required double Price { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public int? Stock { get; set; }
        public bool IsPublished { get; set; }
        public IEnumerable<CategoryDTO>? Categories { get; set; }
        public CategoryDTO? PrimaryCategory { get; set; }
        public ManufacturerDTO? Manufacturer { get; set; }
    }
}
