using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class Supplier: BaseEntity
{
    [Key]
    [Column("SupplierId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid SupplierId  { get; set; }
    
    [Column("Name")]
    public string Name { get; set; }
    
    [Column("Email")]
    public string Email { get; set; }
    
    [Column("ContactName")]
    public string ContactName { get; set; }
    
    [Column("ContactSurname")]
    public string ContactSurname { get; set; }
    
    [Column("ContactNumber")]
    public string ContactNumber { get; set; }
    
    [Column("Phone")]
    public string Phone { get; set; }
    
    [Column("LeadDays")]
    public int LeadDays  { get; set; }
    
    [Column("Rating")]
    public double Rating { get; set; }
}