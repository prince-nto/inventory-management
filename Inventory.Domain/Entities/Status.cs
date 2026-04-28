using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class Status: BaseEntity
{
    [Key]
    [Column("StatusId"), DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int StatusId { get; set; }
    
    [Column("Name")]
    public int Name { get; set; }
}