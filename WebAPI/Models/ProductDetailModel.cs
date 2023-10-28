namespace WebAPI.Models
{
    public class ProductDetailModel
    {

        public required int Id { get; set; }
        public required string Name { get; set; }

        public required double Price { get; set; }

        public IEnumerable<int>? ProductCategoryId { get; set; }
        public IEnumerable<string>? ProductCategoryName { get; set; }

        public int ManufacturerId { get; set; }

        public string? ManufacturerName { get; set; }

    }
}
