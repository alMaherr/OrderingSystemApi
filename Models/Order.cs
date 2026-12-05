namespace OrderingSystemApi.Models;
public class Order
{
     public int ProductId { get; set; }
    public DateTime PlaceedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public List<OrderItem> items {get; set;} = new();
}