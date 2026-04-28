using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class OrderStatuses: BaseEntity
{
    [Key]
    [Column("OrderId")]
    public Guid OrderId { get; set; }
    
    [Key]
    [Column("StatusId")]
    public Guid StatusId { get; set; }
    
    public virtual Order Order { get; set; }
    public virtual Status Status { get; set; }
}