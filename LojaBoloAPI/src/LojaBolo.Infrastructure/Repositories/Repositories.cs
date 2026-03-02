using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Interfaces;
using LojaBolo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LojaBolo.Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(LojaBoloDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetActiveAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().Where(c => c.IsActive).ToListAsync(cancellationToken);

    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId.Value), cancellationToken);
}

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(LojaBoloDbContext context) : base(context) { }

    public override async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
        => await _dbSet.Include(p => p.Category).Where(p => p.CategoryId == categoryId && p.IsActive).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default)
        => await _dbSet.Include(p => p.Category).Where(p => p.IsActive).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IEnumerable<Product>> SearchAsync(string term, CancellationToken cancellationToken = default)
        => await _dbSet.Include(p => p.Category)
            .Where(p => p.IsActive && (p.Name.Contains(term) || p.Description.Contains(term)))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
}

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(LojaBoloDbContext context) : base(context) { }

    public async Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IEnumerable<Order>> GetByCustomerAsync(string customerId, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customerId)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Order>> GetByStatusAsync(Domain.Enums.OrderStatus status, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .Where(o => o.Status == status)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Order>> GetAllWithItemsAsync(CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
}

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(LojaBoloDbContext context) : base(context) { }

    public async Task<Customer?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

    public async Task<bool> UserIdExistsAsync(string userId, CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(c => c.UserId == userId, cancellationToken);
}
