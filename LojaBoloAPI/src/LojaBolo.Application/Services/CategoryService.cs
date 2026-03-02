using AutoMapper;
using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Exceptions;
using LojaBolo.Domain.Interfaces;

namespace LojaBolo.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var categories = await _uow.Categories.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<CategoryResponse>>(categories);
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Category), id);
        return _mapper.Map<CategoryResponse>(category);
    }

    public async Task<CategoryResponse> CreateAsync(CategoryRequest request, CancellationToken ct = default)
    {
        if (await _uow.Categories.NameExistsAsync(request.Name, cancellationToken: ct))
            throw new BusinessRuleException($"A category with name '{request.Name}' already exists.");

        var category = new Category(request.Name, request.Description);
        await _uow.Categories.AddAsync(category, ct);
        await _uow.CommitAsync(ct);
        return _mapper.Map<CategoryResponse>(category);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct = default)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Category), id);

        if (await _uow.Categories.NameExistsAsync(request.Name, id, ct))
            throw new BusinessRuleException($"A category with name '{request.Name}' already exists.");

        category.Update(request.Name, request.Description);
        _uow.Categories.Update(category);
        await _uow.CommitAsync(ct);
        return _mapper.Map<CategoryResponse>(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Category), id);
        category.Deactivate();
        _uow.Categories.Update(category);
        await _uow.CommitAsync(ct);
    }
}
