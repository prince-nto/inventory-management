using System.Text.Json.Serialization;

namespace Inventory.API.ViewModels;

public class CustomerVM: BaseEntityVM
{
    [JsonPropertyName("customerId")]
    public Guid CustomerId { get; set; }
    
    [JsonPropertyName("firstName")]
    public string FirstName { get; set; }
    
    [JsonPropertyName("lastName")]
    public string LastName { get; set; }
    
    [JsonPropertyName("email")]
    public string Email { get; set; }
    
    [JsonPropertyName("phon")]
    public string Phone { get; set; }
    
    
}