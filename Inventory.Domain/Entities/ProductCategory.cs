using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class ProductCategory: BaseEntity
{
    [Key]
    [Column("ProductCategoryId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ProductCategoryId { get; set; }
    
    public string Name { get; set; }
}