namespace OrderingSystemApi.DTOs;

public class OrderResponse
{
    public int OrderId { get; set; }
    public DateTime PlacedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItemResponse> Items { get; set; } = new();
}

public class OrderItemResponse
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceAtOrder { get; set; }
}