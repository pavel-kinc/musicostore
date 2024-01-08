namespace BusinessLayer.DTOs;

public class CategoryDetailDTO
{
    public int? Id { get; set; }
    public required string Name { get; set; }
    public IEnumerable<ProductSummaryDTO>? Products { get; set; }

}