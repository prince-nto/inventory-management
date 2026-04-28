using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class Order: BaseEntity
{
    [Key]
    [Column("OrderId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid OrderId  { get; set; }
    
    [Key]
    [Column("CustomerId")]
    public Guid CustomerId { get; set; }
    
    [Column("Total")]
    public decimal Total { get; set; }
    
    [Column("Notes")]
    public string Notes { get; set; }
    
}