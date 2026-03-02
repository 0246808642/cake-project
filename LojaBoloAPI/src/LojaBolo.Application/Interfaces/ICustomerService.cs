using LojaBolo.Application.DTOs;

namespace LojaBolo.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<CustomerResponse> UpdateProfileAsync(string userId, UpdateCustomerRequest request, CancellationToken ct = default);
    Task<CustomerResponse> UpdateAddressAsync(string userId, UpdateCustomerAddressRequest request, CancellationToken ct = default);
    Task CreateProfileAsync(string userId, string fullName, string phone, CancellationToken ct = default);
}
