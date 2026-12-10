namespace OrderingSystemApi.Models;

public class Product
{
    public bool IsActive { get; set; } = true;
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

}