using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderingSystemApi.Data;
using OrderingSystemApi.Models;
using OrderingSystemApi.DTOs;

namespace OrderingSystemApi.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]

    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        var productIds = request.Items
        .Select(item => item.ProductId)
        .ToList();

        if ( productIds.Distinct().Count() != productIds.Count)
        {
            return BadRequest("List each product only once per order");
        }

        var order = new Order
        {
            PlacedAt= DateTime.UtcNow,
            Status="Pending"
        };

        foreach ( var requestedItem in request.Items)
        {
            var product = await _db.Products.FindAsync(requestedItem.ProductId);

            if (product is null)
            {
                return BadRequest($"Product {requestedItem.ProductId} was not found");
            }

            if (product.StockQuantity < requestedItem.Quantity)
            {
                return BadRequest($"Not enough stock for product {requestedItem.ProductId}");
            }

            product.StockQuantity -= requestedItem.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Product =product,
                Quantity= requestedItem.Quantity,
                UnitPriceAtOrder=product.Price
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return Created($"/orders/{order.OrderId}", order);
    }

}