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

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _db.Orders
        .Include(order => order.Items)
        .ToListAsync();

        var response = orders.Select(order => new OrderResponse
        {
            OrderId= order.OrderId,
            PlacedAt= order.PlacedAt,
            Status=order.Status,
            Items= order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPriceAtOrder = item.UnitPriceAtOrder
            }).ToList()
        }).ToList();

        return Ok(response);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Orders
        .Include(order => order.Items)
        .FirstOrDefaultAsync(order => order.OrderId == id); 

        if (order is null)
        {
            return NotFound();
        }

        var response = new OrderResponse
        {
            OrderId= order.OrderId,
            PlacedAt= order.PlacedAt,
            Status= order.Status,
            Items= order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                Quantity= item.Quantity,
                UnitPriceAtOrder= item.UnitPriceAtOrder
            }).ToList()
        };

        return Ok(response);
    }

    [HttpPost]

    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        var productIds = request.Items
        .Select(item => item.ProductId)
        .ToList();

        if (productIds.Distinct().Count() != productIds.Count)
        {
            return BadRequest("List each product only once per order");
        }

        var order = new Order
        {
            PlacedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        foreach (var requestedItem in request.Items)
        {
            var product = await _db.Products.FindAsync(requestedItem.ProductId);

            if (product is null)
            {
                return BadRequest($"Product {requestedItem.ProductId} was not found");
            }

            if (!product.IsActive)
            {
                return BadRequest($"Product {product.ProductId} is no longer available.");
            }

            if (product.StockQuantity < requestedItem.Quantity)
            {
                return BadRequest($"Not enough stock for product {requestedItem.ProductId}");
            }

            product.StockQuantity -= requestedItem.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Product = product,
                Quantity = requestedItem.Quantity,
                UnitPriceAtOrder = product.Price
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var response = new OrderResponse
        {
            OrderId = order.OrderId,
            PlacedAt = order.PlacedAt,
            Status = order.Status,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,   
                UnitPriceAtOrder = item.UnitPriceAtOrder
            }).ToList()
        };

        return Created($"/orders/{order.OrderId}", response);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateOrderStatusRequest request)
    {
        var order = await _db.Orders.FindAsync(id);

        if (order is null)
        {
            return NotFound();
        }

        order.Status = request.Status;
        await _db.SaveChangesAsync();

        return NoContent();
    }

}