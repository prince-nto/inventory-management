using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class BaseEntity
{
    [Column("CreatedBy")]
    public string CreatedBy { get; set; }
    
    [Column("ModifiedBy")]
    public string ModifiedBy { get; set; }
    
    [Column("DateCreated")]
    public DateTime DateCreated { get; set; }
    
    [Column("DateModified")]
    public DateTime DateModified { get; set; }
}