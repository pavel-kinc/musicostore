using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public required double Price { get; set; }
    public string? Description { get; set; }
    public required int Stock { get; set; }
    public required bool IsPublished { get; set; }
    public int ManufacturerId { get; set; }
    [ForeignKey(nameof(ManufacturerId))] 
    public virtual Manufacturer? Manufacturer { get; set; }
    // public virtual IEnumerable<Order>? Orders { get; set; }
    public virtual ICollection<Category>? Categories { get; set; }
    public virtual ICollection<OrderProduct>? OrderProducts { get; set; }
}