using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class Product: BaseEntity
{
    [Key]
    [Column("ProductId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ProductId  { get; set; }
    
    [Key]
    [Column("SupplierId")]
    public string SupplierId { get; set; }
    
    [Column("SKU")]
    public string SKU { get; set; }
    
    [Column("Name")]
    public string Name { get; set; }
    
    [Column("ProductCategoryId")]
    public string ProductCategoryId { get; set; }
    
    [Column("Description")]
    public string Description { get; set; }
    
    [Column("Cost")]
    public decimal Cost { get; set; }
    
    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
    
    [Column("Stock")]
    public int Stock { get; set; }
    
    [Column("ReOrderPoint")]
    public int ReOrderPoint { get; set; }
    
    [Column("ReOrderQty")]
    public int ReOrderQty { get; set; }
    
    public virtual ProductCategory ProductCategory { get; set; }
    public virtual Supplier Supplier { get; set; }
}