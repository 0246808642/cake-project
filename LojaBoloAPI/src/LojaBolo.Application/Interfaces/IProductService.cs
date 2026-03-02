using LojaBolo.Application.DTOs;

namespace LojaBolo.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponse>> GetAllAsync(bool onlyActive = true, CancellationToken ct = default);
    Task<IEnumerable<ProductResponse>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<IEnumerable<ProductResponse>> SearchAsync(string term, CancellationToken ct = default);
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task AddStockAsync(Guid id, int quantity, CancellationToken ct = default);
}
