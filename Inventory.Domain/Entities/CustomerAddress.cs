using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class CustomerAddress: BaseAddress
{
    [Key]
    [Column("CustomerAddressId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerAddressID { get; set; }
    
    [Key]
    [Column("CustomerId")]
    public Guid CustomerId { get; set; }
    
    public virtual Customer Customer { get; set; }
}