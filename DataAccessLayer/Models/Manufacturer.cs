namespace DataAccessLayer.Models;

public class Manufacturer : BaseEntity
{
    public required string Name { get; set; }
    public virtual IEnumerable<Product>? Products { get; set; }

}