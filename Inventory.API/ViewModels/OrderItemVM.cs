using System.Text.Json.Serialization;

namespace Inventory.API.ViewModels;

public class OrderItemVM : BaseEntityVM
{
    [JsonPropertyName("orderItemId")]
    public Guid OrderItemId  { get; set; }
    
    [JsonPropertyName("productId")]
    public Guid ProductId  { get; set; }
    
    [JsonPropertyName("orderId")]
    public Guid OrderId  { get; set; }
    
    [JsonPropertyName("qty")]
    public int Qty  { get; set; }
    
    [JsonPropertyName("unitPrice")]
    public decimal UnitPrice { get; set; }
    
    [JsonPropertyName("subTotal")]
    public decimal SubTotal { get; set; }
}