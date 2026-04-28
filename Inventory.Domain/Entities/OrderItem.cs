using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class OrderItem: BaseEntity
{
    [Key]
    [Column("OrderItemId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid OrderItemId  { get; set; }
    
    [Key]
    [Column("OrderId")]
    public Guid OrderId  { get; set; }
    
    [Key]
    [Column("ProductId")]
    public Guid ProductId  { get; set; }
    
    [Column("Qty")]
    public int Qty  { get; set; }
    
    [Column("UnitPrice")]
    public decimal UnitPrice  { get; set; }
    
    [Column("SubTotal")]
    public decimal SubTotal  { get; set; }
    
    public virtual Order Order { get; set; }
    public virtual Product Product { get; set; }
}