using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class StockMovement: BaseEntity
{
    [Key]
    [Column("StockMovementId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int StockMovementId  { get; set; }
    
    [Key]
    [Column("ProductId")]
    public Guid ProductId { get; set; }
    
    
    public virtual Product Product { get; set; }
}