using System.Text.Json.Serialization;

namespace Inventory.API.ViewModels;

public class BaseEntityVM
{
    [JsonPropertyName("createdBy")]
    public string CreatedBy { get; set; }
    
    [JsonPropertyName("modifiedBy")]
    public DateTime ModifiedBy { get; set; }
    
    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }
    
    [JsonPropertyName("dateModified")]
    public DateTime DateModified { get; set; }

}