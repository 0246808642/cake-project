using LojaBolo.Domain.Entities;

namespace LojaBolo.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> UserIdExistsAsync(string userId, CancellationToken cancellationToken = default);
}
