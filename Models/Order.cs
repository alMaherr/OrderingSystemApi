namespace OrderingSystemApi.Models;
public class Order
{
     public int OrderId { get; set; }
    public DateTime PlacedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public List<OrderItem> Items {get; set;} = new();
}