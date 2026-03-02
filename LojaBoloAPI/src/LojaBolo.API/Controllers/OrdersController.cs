using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojaBolo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value!;

    private bool IsAdmin => User.IsInRole("Admin");

    /// <summary>List all orders (Admin) or my orders (Customer)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (IsAdmin)
        {
            var all = await _service.GetAllAsync(ct);
            return Ok(new ApiResponse<IEnumerable<OrderResponse>>(true, null, all));
        }

        var mine = await _service.GetByCustomerAsync(UserId, ct);
        return Ok(new ApiResponse<IEnumerable<OrderResponse>>(true, null, mine));
    }

    /// <summary>Get order by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await _service.GetByIdAsync(id, ct);
        if (!IsAdmin && order.CustomerId != UserId)
            return Forbid();
        return Ok(new ApiResponse<OrderResponse>(true, null, order));
    }

    /// <summary>Create a new order</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(UserId, request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<OrderResponse>(true, "Order created.", result));
    }

    /// <summary>Update order status (Admin only)</summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateStatusAsync(id, request, ct);
        return Ok(new ApiResponse<OrderResponse>(true, "Order status updated.", result));
    }

    /// <summary>Cancel an order</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, [FromQuery] string reason = "Cancelled by customer", CancellationToken ct = default)
    {
        var order = await _service.GetByIdAsync(id, ct);
        if (!IsAdmin && order.CustomerId != UserId)
            return Forbid();
        await _service.CancelAsync(id, reason, ct);
        return Ok(new ApiResponse<object>(true, "Order cancelled.", null));
    }
}
