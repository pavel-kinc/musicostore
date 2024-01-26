using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public required double Price { get; set; }
    public string? Description { get; set; }
    public required int Stock { get; set; }
    public required bool IsPublished { get; set; }
    public string? Image { get; set; }
    public int ManufacturerId { get; set; }
    [ForeignKey(nameof(ManufacturerId))] 
    public virtual Manufacturer? Manufacturer { get; set; }
    // public virtual IEnumerable<Order>? Orders { get; set; }
    public virtual ICollection<Category>? Categories { get; set; }

    public int? PrimaryCategoryId { get; set; }
    public virtual Category? PrimaryCategory => PrimaryCategoryId != null ? Categories?.ElementAtOrDefault((int)PrimaryCategoryId) : null;

    public virtual ICollection<OrderProduct>? OrderProducts { get; set; }
}