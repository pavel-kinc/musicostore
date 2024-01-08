namespace BusinessLayer.DTOs
{
    public class ProductSummaryDTO
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required double Price { get; set; }
        public int? Stock { get; set; }
        public bool IsPublished { get; set; }
        public string? PrimaryCategory { get; set; }

        public string? Manufacturer { get; set; }
    }
}
