using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

public class BaseAddress
{
    [Column("StreetAddress1"), MaxLength(50)]
    public string StreetAddress1 { get; set; }
    
    [Column("StreetAddress2"), MaxLength(50)]
    public string StreetAddress2 { get; set; }
    
    [Column("Suburb"), MaxLength(50)]
    public string Suburb { get; set; }
    
    [Column("City"), MaxLength(50)]
    public string City { get; set; }
}