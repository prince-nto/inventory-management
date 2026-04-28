using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class Customer : BaseEntity
{
    [Key]
    [Column("CustomerId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid CustomerId  { get; set; }
    
    [Column("FirstName"), MaxLength(20)]
    public string FirstName { get; set; }
    
    [Column("LastName"), MaxLength(20)]
    public string LastName { get; set; }
    
    [Column("Email"), MaxLength(20)]
    public string Email { get; set; }
    
    [Column("Phone"), MaxLength(20)]
    public string Phone { get; set; }
}