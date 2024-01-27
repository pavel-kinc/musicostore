using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models;

public class Order : BaseEntity
{
    public int UserId { get; set; }
    
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }

    public string Address { get; set; } = "";

    public virtual OrderStatusEnum Status { get; set; } = OrderStatusEnum.Opened;
    public virtual ICollection<OrderProduct>? OrderProducts { get; set; }
}