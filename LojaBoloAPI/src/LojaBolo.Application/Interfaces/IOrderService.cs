using LojaBolo.Application.DTOs;

namespace LojaBolo.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<OrderResponse>> GetByCustomerAsync(string customerId, CancellationToken ct = default);
    Task<OrderResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<OrderResponse> CreateAsync(string customerId, CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderResponse> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken ct = default);
    Task CancelAsync(Guid id, string reason, CancellationToken ct = default);
}
