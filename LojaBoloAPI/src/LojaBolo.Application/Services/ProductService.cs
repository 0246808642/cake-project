using AutoMapper;
using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Exceptions;
using LojaBolo.Domain.Interfaces;
using LojaBolo.Domain.ValueObjects;

namespace LojaBolo.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync(bool onlyActive = true, CancellationToken ct = default)
    {
        var products = onlyActive
            ? await _uow.Products.GetActiveProductsAsync(ct)
            : await _uow.Products.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ProductResponse>>(products);
    }

    public async Task<IEnumerable<ProductResponse>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        var products = await _uow.Products.GetByCategoryAsync(categoryId, ct);
        return _mapper.Map<IEnumerable<ProductResponse>>(products);
    }

    public async Task<IEnumerable<ProductResponse>> SearchAsync(string term, CancellationToken ct = default)
    {
        var products = await _uow.Products.SearchAsync(term, ct);
        return _mapper.Map<IEnumerable<ProductResponse>>(products);
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken ct = default)
    {
        var categoryExists = await _uow.Categories.GetByIdAsync(request.CategoryId, ct);
        if (categoryExists is null)
            throw new NotFoundException(nameof(Category), request.CategoryId);

        var price = new Money(request.Price);
        var product = new Product(request.Name, request.Description, price, request.CategoryId, request.StockQuantity, request.ImageUrl);
        await _uow.Products.AddAsync(product, ct);
        await _uow.CommitAsync(ct);

        // Reload with category navigation
        var saved = await _uow.Products.GetByIdAsync(product.Id, ct) ?? product;
        return _mapper.Map<ProductResponse>(saved);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);

        if (await _uow.Categories.GetByIdAsync(request.CategoryId, ct) is null)
            throw new NotFoundException(nameof(Category), request.CategoryId);

        var price = new Money(request.Price);
        product.Update(request.Name, request.Description, price, request.CategoryId, request.ImageUrl);
        product.UpdateStock(request.StockQuantity);
        _uow.Products.Update(product);
        await _uow.CommitAsync(ct);
        return _mapper.Map<ProductResponse>(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        product.Deactivate();
        _uow.Products.Update(product);
        await _uow.CommitAsync(ct);
    }

    public async Task AddStockAsync(Guid id, int quantity, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Product), id);
        product.AddStock(quantity);
        _uow.Products.Update(product);
        await _uow.CommitAsync(ct);
    }
}
