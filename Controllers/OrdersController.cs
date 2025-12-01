using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureOrderAPI.Data;
using SecureOrderAPI.DTOs;
using SecureOrderAPI.Models;

namespace SecureOrderAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public OrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Helper to get the current authenticated user's id from the JWT
    private string CurrentUserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetOrders()
    {
        var userId = CurrentUserId;
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .Select(o => new OrderResponse(o.Id, o.ProductName, o.Quantity, o.UnitPrice, o.TotalAmount))
            .ToListAsync();

        return Ok(orders);
    }

    // GET: api/orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponse>> GetOrder(int id)
    {
        var userId = CurrentUserId;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null) return NotFound();
        return Ok(new OrderResponse(order.Id, order.ProductName, order.Quantity, order.UnitPrice, order.TotalAmount));
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateOrder(CreateOrderDto dto)
    {
        var userId = CurrentUserId;
        var total = dto.Quantity * dto.UnitPrice;
        var order = new Order
        {
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            TotalAmount = total,
            UserId = userId
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new OrderResponse(order.Id, order.ProductName, order.Quantity, order.UnitPrice, order.TotalAmount));
    }

    // PUT: api/orders/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, UpdateOrderDto dto)
    {
        var userId = CurrentUserId;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null) return NotFound();

        order.ProductName = dto.ProductName;
        order.Quantity = dto.Quantity;
        order.UnitPrice = dto.UnitPrice;
        order.TotalAmount = dto.Quantity * dto.UnitPrice;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/orders/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var userId = CurrentUserId;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null) return NotFound();

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
