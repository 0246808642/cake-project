using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojaBolo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    /// <summary>List all active products</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponse>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyActive = true, CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(onlyActive, ct);
        return Ok(new ApiResponse<IEnumerable<ProductResponse>>(true, null, result));
    }

    /// <summary>Get products by category</summary>
    [HttpGet("by-category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId, CancellationToken ct)
    {
        var result = await _service.GetByCategoryAsync(categoryId, ct);
        return Ok(new ApiResponse<IEnumerable<ProductResponse>>(true, null, result));
    }

    /// <summary>Search products by name or description</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(term)) return BadRequest("Search term is required.");
        var result = await _service.SearchAsync(term, ct);
        return Ok(new ApiResponse<IEnumerable<ProductResponse>>(true, null, result));
    }

    /// <summary>Get product by ID</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(new ApiResponse<ProductResponse>(true, null, result));
    }

    /// <summary>Create a new product (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), 201)]
    public async Task<IActionResult> Create([FromBody] ProductRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<ProductResponse>(true, "Product created.", result));
    }

    /// <summary>Update a product (Admin only)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProductRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<ProductResponse>(true, "Product updated.", result));
    }

    /// <summary>Add stock to a product (Admin only)</summary>
    [HttpPatch("{id:guid}/stock")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddStock(Guid id, [FromBody] AddStockRequest request, CancellationToken ct)
    {
        await _service.AddStockAsync(id, request.Quantity, ct);
        return Ok(new ApiResponse<object>(true, $"Added {request.Quantity} units to stock.", null));
    }

    /// <summary>Deactivate a product (Admin only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}

public record AddStockRequest(int Quantity);
