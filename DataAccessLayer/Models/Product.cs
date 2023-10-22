using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models;

public class Product : BaseEntity
{
    public required string Name { get; set; }

    public required double Price { get; set; }
    public int ProductCategoryId { get; set; }

    [ForeignKey(nameof(ProductCategoryId))]
    public virtual ProductCategory? ProductCategory { get; set; }

    public int ManufacturerId { get; set; }

    [ForeignKey(nameof(ManufacturerId))] public virtual Manufacturer? Manufacturer { get; set; }

    public virtual IEnumerable<Order>? Orders { get; set; }
}