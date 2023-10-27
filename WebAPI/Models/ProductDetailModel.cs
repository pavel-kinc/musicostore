namespace WebAPI.Models
{
    public class ProductDetailModel
    {

        public required int Id { get; set; }
        public required string Name { get; set; }

        public required double Price { get; set; }

        public int ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }

        public int ManufacturerId { get; set; }

        public string? ManufacturerName { get; set; }

    }
}
