using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojaBolo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    public CustomersController(ICustomerService service) => _service = service;

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value!;

    /// <summary>Get my profile</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<CustomerResponse>), 200)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var result = await _service.GetByUserIdAsync(UserId, ct);
        return Ok(new ApiResponse<CustomerResponse>(true, null, result));
    }

    /// <summary>Update my profile</summary>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateCustomerRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateProfileAsync(UserId, request, ct);
        return Ok(new ApiResponse<CustomerResponse>(true, "Profile updated.", result));
    }

    /// <summary>Update my delivery address</summary>
    [HttpPut("me/address")]
    public async Task<IActionResult> UpdateAddress([FromBody] UpdateCustomerAddressRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAddressAsync(UserId, request, ct);
        return Ok(new ApiResponse<CustomerResponse>(true, "Address updated.", result));
    }
}
