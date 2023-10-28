namespace DataAccessLayer.Models;

public class Category : BaseEntity
{
    public required string Name { get; set; }
    public virtual IEnumerable<Product>? Products { get; set; }
}