namespace BusinessLayer.DTOs
{
    public class ProductDetailModel
    {

        public required int Id { get; set; }
        public required string Name { get; set; }

        public required double Price { get; set; }

        public string? Description { get; set; }

        public IEnumerable<int>? CategoryIds { get; set; }
        public IEnumerable<string>? CategoryNames { get; set; }

        public int ManufacturerId { get; set; }

        public string? ManufacturerName { get; set; }

    }
}
