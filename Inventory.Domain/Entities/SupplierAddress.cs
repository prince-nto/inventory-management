using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class SupplierAddress: BaseAddress
{
    [Key]
    [Column("SupplierAddressId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SupplierAddressID { get; set; }
    
    [Key]
    [Column("SupplierId")]
    public Guid SupplierId { get; set; }
    
    public  virtual Supplier Supplier { get; set; }
}